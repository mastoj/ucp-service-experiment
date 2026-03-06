using System.ComponentModel;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace UcpService.Api.CheckoutSession;

public sealed record CreateCheckoutSessionRequest
{
    [Description("Line items the shopper selected for checkout.")]
    [JsonPropertyName("line_items")]
    public List<CreateCheckoutLineItemRequest> LineItems { get; init; } = [];

    [Description("Three-letter ISO currency code, for example USD.")]
    [JsonPropertyName("currency")]
    public string Currency { get; init; } = string.Empty;
}

public sealed record CreateCheckoutLineItemRequest
{
    [Description("Product item reference from your catalog/feed.")]
    [JsonPropertyName("item")]
    public CheckoutItemReference Item { get; init; } = new();

    [Description("Requested quantity for this line item.")]
    [JsonPropertyName("quantity")]
    public int Quantity { get; init; }
}

public sealed record UpdateCheckoutSessionRequest
{
    [Description("Checkout session identifier.")]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [Description("Buyer data collected during checkout.")]
    [JsonPropertyName("buyer")]
    public CheckoutBuyer? Buyer { get; init; }

    [Description("Checkout currency.")]
    [JsonPropertyName("currency")]
    public string? Currency { get; init; }

    [Description("Current line items in checkout.")]
    [JsonPropertyName("line_items")]
    public List<CheckoutLineItem>? LineItems { get; init; }

    [Description("Current checkout totals.")]
    [JsonPropertyName("totals")]
    public List<CheckoutTotal>? Totals { get; init; }

    [Description("Fulfillment methods, destinations, and shipping options.")]
    [JsonPropertyName("fulfillment")]
    public CheckoutFulfillment? Fulfillment { get; init; }

    [Description("Payment selection and instrument data.")]
    [JsonPropertyName("payment")]
    public CheckoutPayment? Payment { get; init; }
}

public sealed record CompleteCheckoutSessionRequest
{
    [Description("Payment data used to place the order, including provider token.")]
    [JsonPropertyName("payment")]
    public CheckoutPayment? Payment { get; init; }

    [Description("Optional risk signals payload sent by Google.")]
    [JsonPropertyName("risk_signals")]
    public JsonElement? RiskSignals { get; init; }
}

public sealed record CheckoutSessionResponse
{
    [Description("UCP protocol metadata and enabled capabilities.")]
    [JsonPropertyName("ucp")]
    public UcpMetadata? Ucp { get; init; }

    [Description("Unique checkout session identifier.")]
    [JsonPropertyName("id")]
    public string Id { get; init; } = string.Empty;

    [Description("Current state: incomplete, requires_escalation, completed, or canceled.")]
    [JsonPropertyName("status")]
    public string Status { get; init; } = string.Empty;

    [Description("Optional status message for local demos and diagnostics.")]
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    [Description("Validation and guidance messages for checkout progression.")]
    [JsonPropertyName("messages")]
    public List<CheckoutMessage>? Messages { get; init; }

    [Description("Three-letter ISO currency code.")]
    [JsonPropertyName("currency")]
    public string? Currency { get; init; }

    [Description("Checkout line items including quantities and pricing.")]
    [JsonPropertyName("line_items")]
    public List<CheckoutLineItem>? LineItems { get; init; }

    [Description("Checkout-level totals such as subtotal, shipping, tax, and total.")]
    [JsonPropertyName("totals")]
    public List<CheckoutTotal>? Totals { get; init; }

    [Description("Buyer details.")]
    [JsonPropertyName("buyer")]
    public CheckoutBuyer? Buyer { get; init; }

    [Description("Fulfillment options and selected destination/option.")]
    [JsonPropertyName("fulfillment")]
    public CheckoutFulfillment? Fulfillment { get; init; }

    [Description("Checkout payment details and selected instrument.")]
    [JsonPropertyName("payment")]
    public CheckoutPayment? Payment { get; init; }

    [Description("Required legal links such as terms_of_service and privacy_policy.")]
    [JsonPropertyName("links")]
    public List<CheckoutLink>? Links { get; init; }

    [Description("Order details when checkout reaches completed status.")]
    [JsonPropertyName("order")]
    public CheckoutOrder? Order { get; init; }

    [Description("URL to continue checkout outside Google UI when escalation is required.")]
    [JsonPropertyName("continue_url")]
    public string? ContinueUrl { get; init; }
}

public sealed record UcpMetadata
{
    [JsonPropertyName("version")]
    public string Version { get; init; } = string.Empty;

    [JsonPropertyName("capabilities")]
    public Dictionary<string, List<UcpCapability>>? Capabilities { get; init; }

    [JsonPropertyName("payment_handlers")]
    public Dictionary<string, List<UcpPaymentHandler>>? PaymentHandlers { get; init; }
}

public sealed record UcpCapability
{
    [JsonPropertyName("version")]
    public string Version { get; init; } = string.Empty;

    [JsonPropertyName("extends")]
    public string? Extends { get; init; }
}

public sealed record UcpPaymentHandler
{
    [JsonPropertyName("id")]
    public string Id { get; init; } = string.Empty;

    [JsonPropertyName("version")]
    public string Version { get; init; } = string.Empty;

    [JsonPropertyName("spec")]
    public string? Spec { get; init; }

    [JsonPropertyName("schema")]
    public string? Schema { get; init; }

    [JsonPropertyName("config")]
    public JsonElement? Config { get; init; }
}

public sealed record CheckoutLineItem
{
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonPropertyName("item")]
    public CheckoutItem? Item { get; init; }

    [JsonPropertyName("quantity")]
    public int Quantity { get; init; }

    [JsonPropertyName("totals")]
    public List<CheckoutTotal>? Totals { get; init; }
}

public record CheckoutItemReference
{
    [JsonPropertyName("id")]
    public string Id { get; init; } = string.Empty;

    [JsonPropertyName("title")]
    public string? Title { get; init; }
}

public sealed record CheckoutItem : CheckoutItemReference
{
    [JsonPropertyName("price")]
    public long? Price { get; init; }

    [JsonPropertyName("image_url")]
    public string? ImageUrl { get; init; }
}

public sealed record CheckoutTotal
{
    [JsonPropertyName("type")]
    public string Type { get; init; } = string.Empty;

    [JsonPropertyName("display_text")]
    public string? DisplayText { get; init; }

    [JsonPropertyName("amount")]
    public long Amount { get; init; }
}

public sealed record CheckoutBuyer
{
    [JsonPropertyName("first_name")]
    public string? FirstName { get; init; }

    [JsonPropertyName("last_name")]
    public string? LastName { get; init; }

    [JsonPropertyName("email")]
    public string? Email { get; init; }
}

public sealed record CheckoutFulfillment
{
    [JsonPropertyName("methods")]
    public List<CheckoutFulfillmentMethod>? Methods { get; init; }

    [JsonPropertyName("available_methods")]
    public List<CheckoutFulfillmentMethod>? AvailableMethods { get; init; }
}

public sealed record CheckoutFulfillmentMethod
{
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonPropertyName("type")]
    public string? Type { get; init; }

    [JsonPropertyName("line_item_ids")]
    public List<string>? LineItemIds { get; init; }

    [JsonPropertyName("destinations")]
    public List<CheckoutDestination>? Destinations { get; init; }

    [JsonPropertyName("selected_destination_id")]
    public string? SelectedDestinationId { get; init; }

    [JsonPropertyName("groups")]
    public List<CheckoutFulfillmentGroup>? Groups { get; init; }
}

public sealed record CheckoutDestination
{
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonPropertyName("postal_code")]
    public string? PostalCode { get; init; }

    [JsonPropertyName("country")]
    public string? Country { get; init; }

    [JsonPropertyName("address_locality")]
    public string? AddressLocality { get; init; }

    [JsonPropertyName("address_region")]
    public string? AddressRegion { get; init; }
}

public sealed record CheckoutFulfillmentGroup
{
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonPropertyName("line_item_ids")]
    public List<string>? LineItemIds { get; init; }

    [JsonPropertyName("selected_option_id")]
    public string? SelectedOptionId { get; init; }

    [JsonPropertyName("options")]
    public List<CheckoutFulfillmentOption>? Options { get; init; }
}

public sealed record CheckoutFulfillmentOption
{
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonPropertyName("title")]
    public string? Title { get; init; }

    [JsonPropertyName("totals")]
    public List<CheckoutTotal>? Totals { get; init; }
}

public sealed record CheckoutPayment
{
    [JsonPropertyName("selected_instrument_id")]
    public string? SelectedInstrumentId { get; init; }

    [JsonPropertyName("instruments")]
    public List<CheckoutPaymentInstrument>? Instruments { get; init; }
}

public sealed record CheckoutPaymentInstrument
{
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonPropertyName("handler_id")]
    public string? HandlerId { get; init; }

    [JsonPropertyName("type")]
    public string? Type { get; init; }

    [JsonPropertyName("brand")]
    public string? Brand { get; init; }

    [JsonPropertyName("last_digits")]
    public string? LastDigits { get; init; }

    [JsonPropertyName("rich_text_description")]
    public string? RichTextDescription { get; init; }

    [JsonPropertyName("credential")]
    public CheckoutPaymentCredential? Credential { get; init; }

    [JsonPropertyName("selected")]
    public bool? Selected { get; init; }
}

public sealed record CheckoutPaymentCredential
{
    [JsonPropertyName("token")]
    public string? Token { get; init; }

    [JsonPropertyName("type")]
    public string? Type { get; init; }
}

public sealed record CheckoutMessage
{
    [JsonPropertyName("type")]
    public string Type { get; init; } = string.Empty;

    [JsonPropertyName("code")]
    public string Code { get; init; } = string.Empty;

    [JsonPropertyName("path")]
    public string? Path { get; init; }

    [JsonPropertyName("content_type")]
    public string? ContentType { get; init; }

    [JsonPropertyName("content")]
    public string Content { get; init; } = string.Empty;

    [JsonPropertyName("severity")]
    public string Severity { get; init; } = string.Empty;
}

public sealed record CheckoutLink
{
    [JsonPropertyName("type")]
    public string Type { get; init; } = string.Empty;

    [JsonPropertyName("url")]
    public string Url { get; init; } = string.Empty;

    [JsonPropertyName("title")]
    public string? Title { get; init; }
}

public sealed record CheckoutOrder
{
    [JsonPropertyName("id")]
    public string Id { get; init; } = string.Empty;

    [JsonPropertyName("permalink_url")]
    public string? PermalinkUrl { get; init; }
}

