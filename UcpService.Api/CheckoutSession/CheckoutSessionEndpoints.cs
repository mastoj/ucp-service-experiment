using System.ComponentModel;
using DotNext;
using UcpService.Api.CheckoutSession;

public static class CheckoutSessionEndpoints
{
    public static void MapCheckoutSessionEndpoints(this WebApplication app)
    {
        var group = app
            .MapGroup("/checkout-sessions")
            .WithTags("UCP Checkout Sessions");

        group.MapPost("/", CreateCheckoutSession)
            .WithName("CreateCheckoutSession")
            .WithSummary("Create checkout session")
            .WithDescription("Creates a new UCP checkout session for a cart and returns the session state.")
            .Accepts<CreateCheckoutSessionRequest>("application/json")
            .Produces<CheckoutSessionResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest);

        group.MapGet("/{id}", GetCheckoutSession)
            .WithName("GetCheckoutSession")
            .WithSummary("Get checkout session")
            .WithDescription("Retrieves a UCP checkout session by its identifier.")
            .Produces<CheckoutSessionResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPut("/{id}", UpdateCheckoutSession)
            .WithName("UpdateCheckoutSession")
            .WithSummary("Update checkout session")
            .WithDescription("Updates mutable checkout session fields in UCP.")
            .Accepts<UpdateCheckoutSessionRequest>("application/json")
            .Produces<CheckoutSessionResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPost("/{id}/complete", CompleteCheckoutSession)
            .WithName("CompleteCheckoutSession")
            .WithSummary("Complete checkout session")
            .WithDescription("Completes a checkout session after successful payment authorization.")
            .Accepts<CompleteCheckoutSessionRequest>("application/json")
            .Produces<CheckoutSessionResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        group.MapPost("/{id}/cancel", CancelCheckoutSession)
            .WithName("CancelCheckoutSession")
            .WithSummary("Cancel checkout session")
            .WithDescription("Cancels a checkout session and prevents further updates.")
            .Produces<CheckoutSessionResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);
    }

    private static async Task<IResult> CreateCheckoutSession(
        CreateCheckoutSessionRequest request,
        ICheckoutSessionService service,
        CancellationToken cancellationToken)
    {
        var result = await service.CreateAsync(request, cancellationToken);
        return ToHttpResult(result, checkoutSession =>
            Results.Created($"/checkout-sessions/{checkoutSession.Id}", checkoutSession));
    }

    private static async Task<IResult> GetCheckoutSession(
        [Description("Checkout session identifier.")] string id,
        ICheckoutSessionService service,
        CancellationToken cancellationToken)
    {
        var result = await service.GetAsync(id, cancellationToken);
        return ToHttpResult(result, Results.Ok);
    }

    private static async Task<IResult> UpdateCheckoutSession(
        [Description("Checkout session identifier.")] string id,
        UpdateCheckoutSessionRequest request,
        ICheckoutSessionService service,
        CancellationToken cancellationToken)
    {
        var result = await service.UpdateAsync(id, request, cancellationToken);
        return ToHttpResult(result, Results.Ok);
    }

    private static async Task<IResult> CompleteCheckoutSession(
        [Description("Checkout session identifier.")] string id,
        CompleteCheckoutSessionRequest request,
        ICheckoutSessionService service,
        CancellationToken cancellationToken)
    {
        var result = await service.CompleteAsync(id, request, cancellationToken);
        return ToHttpResult(result, Results.Ok);
    }

    private static async Task<IResult> CancelCheckoutSession(
        [Description("Checkout session identifier.")] string id,
        ICheckoutSessionService service,
        CancellationToken cancellationToken)
    {
        var result = await service.CancelAsync(id, cancellationToken);
        return ToHttpResult(result, Results.Ok);
    }

    private static IResult ToHttpResult(Result<CheckoutSessionResponse> result, Func<CheckoutSessionResponse, IResult> onSuccess)
    {
        if (result.IsSuccessful)
        {
            return onSuccess(result.Value);
        }

        return result.Error switch
        {
            KeyNotFoundException notFound => Results.Problem(
                title: "Checkout session not found",
                detail: notFound.Message,
                statusCode: StatusCodes.Status404NotFound),
            InvalidOperationException conflict => Results.Problem(
                title: "Checkout session state conflict",
                detail: conflict.Message,
                statusCode: StatusCodes.Status409Conflict),
            Exception badRequest => Results.Problem(
                title: "Invalid checkout request",
                detail: badRequest.Message,
                statusCode: StatusCodes.Status400BadRequest),
        };
    }

}