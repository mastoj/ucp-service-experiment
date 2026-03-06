using DotNext;
using Marten;

namespace UcpService.Api.CheckoutSession;

public interface ICheckoutSessionService
{
    ValueTask<Result<CheckoutSessionResponse>> CreateAsync(CreateCheckoutSessionRequest request, CancellationToken cancellationToken = default);

    ValueTask<Result<CheckoutSessionResponse>> GetAsync(string id, CancellationToken cancellationToken = default);

    ValueTask<Result<CheckoutSessionResponse>> UpdateAsync(string id, UpdateCheckoutSessionRequest request, CancellationToken cancellationToken = default);

    ValueTask<Result<CheckoutSessionResponse>> CompleteAsync(string id, CompleteCheckoutSessionRequest request, CancellationToken cancellationToken = default);

    ValueTask<Result<CheckoutSessionResponse>> CancelAsync(string id, CancellationToken cancellationToken = default);
}

public sealed class CheckoutSessionService : ICheckoutSessionService
{
    private readonly IDocumentStore store;

    public CheckoutSessionService(IDocumentStore store)
    {
        this.store = store;
    }

    public async ValueTask<Result<CheckoutSessionResponse>> CreateAsync(CreateCheckoutSessionRequest request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (request.LineItems.Count == 0)
        {
            return Result.FromException<CheckoutSessionResponse>(new ArgumentException("At least one line item is required."));
        }

        if (string.IsNullOrWhiteSpace(request.Currency))
        {
            return Result.FromException<CheckoutSessionResponse>(new ArgumentException("Currency is required."));
        }

        var id = $"session_{Guid.NewGuid():N}";
        var lineItems = request.LineItems.Select((lineItem, index) => new CheckoutLineItem
        {
            Id = $"line_{index + 1}",
            Item = new CheckoutItem
            {
                Id = lineItem.Item.Id,
                Title = lineItem.Item.Title,
            },
            Quantity = lineItem.Quantity,
            Totals = [
                new CheckoutTotal { Type = "subtotal", Amount = 0 },
                new CheckoutTotal { Type = "total", Amount = 0 },
            ]
        }).ToList();

        var checkoutSession = new CheckoutSessionResponse
        {
            Id = id,
            Status = "incomplete",
            Currency = request.Currency,
            LineItems = lineItems,
            Totals = [
                new CheckoutTotal { Type = "subtotal", Amount = 0 },
                new CheckoutTotal { Type = "tax", Amount = 0 },
                new CheckoutTotal { Type = "total", Amount = 0 },
            ],
            Links = [
                new CheckoutLink
                {
                    Type = "terms_of_service",
                    Url = "https://merchant.example.com/terms",
                    Title = "Terms of Service"
                },
                new CheckoutLink
                {
                    Type = "privacy_policy",
                    Url = "https://merchant.example.com/privacy",
                    Title = "Privacy Policy"
                }
            ],
            Message = "Checkout session created."
        };

        try
        {
            await using var session = store.LightweightSession();
            session.Store(new CheckoutSessionDocument
            {
                Id = id,
                Session = checkoutSession
            });
            await session.SaveChangesAsync(cancellationToken);
        }
        catch (Exception e)
        {
            return Result.FromException<CheckoutSessionResponse>(e);
        }

        return Result.FromValue(checkoutSession);
    }

    public async ValueTask<Result<CheckoutSessionResponse>> GetAsync(string id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        try
        {
            await using var session = store.LightweightSession();
            var document = await session.LoadAsync<CheckoutSessionDocument>(id, cancellationToken);
            if (document is null)
            {
                return Result.FromException<CheckoutSessionResponse>(new KeyNotFoundException($"Checkout session '{id}' was not found."));
            }

            return Result.FromValue(document.Session);
        }
        catch (Exception e)
        {
            return Result.FromException<CheckoutSessionResponse>(e);
        }
    }

    public async ValueTask<Result<CheckoutSessionResponse>> UpdateAsync(string id, UpdateCheckoutSessionRequest request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var currentResult = await GetAsync(id, cancellationToken);
        if (!currentResult.IsSuccessful)
        {
            return currentResult;
        }

        var existing = currentResult.Value;

        if (!string.IsNullOrWhiteSpace(request.Id) && !id.Equals(request.Id, StringComparison.OrdinalIgnoreCase))
        {
            return Result.FromException<CheckoutSessionResponse>(new ArgumentException("Request id does not match route id."));
        }

        if (string.Equals(existing.Status, "completed", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(existing.Status, "canceled", StringComparison.OrdinalIgnoreCase))
        {
            return Result.FromException<CheckoutSessionResponse>(new InvalidOperationException($"Cannot update checkout session in '{existing.Status}' status."));
        }

        var updated = existing with
        {
            Buyer = request.Buyer ?? existing.Buyer,
            Currency = request.Currency ?? existing.Currency,
            LineItems = request.LineItems ?? existing.LineItems,
            Totals = request.Totals ?? existing.Totals,
            Fulfillment = request.Fulfillment ?? existing.Fulfillment,
            Payment = request.Payment ?? existing.Payment,
            Message = "Checkout session updated."
        };

        return await SaveSessionAsync(updated, cancellationToken);
    }

    public async ValueTask<Result<CheckoutSessionResponse>> CompleteAsync(string id, CompleteCheckoutSessionRequest request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var currentResult = await GetAsync(id, cancellationToken);
        if (!currentResult.IsSuccessful)
        {
            return currentResult;
        }

        var existing = currentResult.Value;

        if (string.Equals(existing.Status, "completed", StringComparison.OrdinalIgnoreCase))
        {
            return Result.FromException<CheckoutSessionResponse>(new InvalidOperationException("Checkout session is already completed."));
        }

        if (string.Equals(existing.Status, "canceled", StringComparison.OrdinalIgnoreCase))
        {
            return Result.FromException<CheckoutSessionResponse>(new InvalidOperationException("Canceled checkout session cannot be completed."));
        }

        if (request.Payment?.Instruments is not { Count: > 0 })
        {
            return Result.FromException<CheckoutSessionResponse>(new ArgumentException("At least one payment instrument is required to complete checkout."));
        }

        var orderId = $"order_{Guid.NewGuid():N}";
        var updated = existing with
        {
            Status = "completed",
            Payment = request.Payment,
            Order = new CheckoutOrder
            {
                Id = orderId,
                PermalinkUrl = $"https://merchant.example.com/orders/{id}"
            },
            Message = "Checkout session completed."
        };

        var saveResult = await SaveSessionAsync(updated, cancellationToken);
        if (!saveResult.IsSuccessful)
        {
            return saveResult;
        }

        try
        {
            await using var session = store.LightweightSession();
            session.Store(new CheckoutOrderDocument
            {
                Id = orderId,
                CheckoutSessionId = id,
                Order = updated.Order!
            });
            await session.SaveChangesAsync(cancellationToken);
        }
        catch (Exception e)
        {
            return Result.FromException<CheckoutSessionResponse>(e);
        }

        return saveResult;
    }

    public async ValueTask<Result<CheckoutSessionResponse>> CancelAsync(string id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var currentResult = await GetAsync(id, cancellationToken);
        if (!currentResult.IsSuccessful)
        {
            return currentResult;
        }

        var existing = currentResult.Value;

        if (string.Equals(existing.Status, "completed", StringComparison.OrdinalIgnoreCase))
        {
            return Result.FromException<CheckoutSessionResponse>(new InvalidOperationException("Completed checkout session cannot be canceled."));
        }

        if (string.Equals(existing.Status, "canceled", StringComparison.OrdinalIgnoreCase))
        {
            return Result.FromException<CheckoutSessionResponse>(new InvalidOperationException("Checkout session is already canceled."));
        }

        var updated = existing with
        {
            Status = "canceled",
            Message = "Checkout session canceled."
        };

        return await SaveSessionAsync(updated, cancellationToken);
    }

    private async Task<Result<CheckoutSessionResponse>> SaveSessionAsync(CheckoutSessionResponse session, CancellationToken cancellationToken)
    {
        try
        {
            await using var documentSession = store.LightweightSession();
            documentSession.Store(new CheckoutSessionDocument
            {
                Id = session.Id,
                Session = session
            });
            await documentSession.SaveChangesAsync(cancellationToken);
            return Result.FromValue(session);
        }
        catch (Exception e)
        {
            return Result.FromException<CheckoutSessionResponse>(e);
        }
    }

}

public sealed class CheckoutSessionDocument
{
    public string Id { get; set; } = string.Empty;

    public CheckoutSessionResponse Session { get; set; } = new();
}

public sealed class CheckoutOrderDocument
{
    public string Id { get; set; } = string.Empty;

    public string CheckoutSessionId { get; set; } = string.Empty;

    public CheckoutOrder Order { get; set; } = new();
}
