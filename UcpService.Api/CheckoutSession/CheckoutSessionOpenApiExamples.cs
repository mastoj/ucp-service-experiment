using System.Text.Json.Nodes;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace UcpService.Api.CheckoutSession;

public static class CheckoutSessionOpenApiExamples
{
    public static Task AddExamplesAsync(OpenApiOperation operation, OpenApiOperationTransformerContext context, CancellationToken cancellationToken)
    {
        var relativePath = context.Description.RelativePath?.TrimStart('/') ?? string.Empty;
        var method = context.Description.HttpMethod?.ToUpperInvariant();

        if (method == "POST" && relativePath == "checkout-sessions")
        {
            SetRequestExample(operation, CreateCheckoutRequestExample);
            SetResponseExample(operation, "201", CreateCheckoutResponseExample);
        }
        else if (method == "GET" && relativePath == "checkout-sessions/{id}")
        {
            SetResponseExample(operation, "200", GetCheckoutResponseExample);
        }
        else if (method == "PUT" && relativePath == "checkout-sessions/{id}")
        {
            SetRequestExample(operation, UpdateCheckoutRequestExample);
            SetResponseExample(operation, "200", UpdateCheckoutResponseExample);
        }
        else if (method == "POST" && relativePath == "checkout-sessions/{id}/complete")
        {
            SetRequestExample(operation, CompleteCheckoutRequestExample);
            SetResponseExample(operation, "200", CompleteCheckoutResponseExample);
        }
        else if (method == "POST" && relativePath == "checkout-sessions/{id}/cancel")
        {
            SetResponseExample(operation, "200", CancelCheckoutResponseExample);
        }

        return Task.CompletedTask;
    }

    private static void SetRequestExample(OpenApiOperation operation, string json)
    {
        if (operation.RequestBody?.Content is null)
        {
            return;
        }

        if (operation.RequestBody.Content.TryGetValue("application/json", out var mediaType))
        {
            mediaType.Example = JsonNode.Parse(json);
        }
    }

    private static void SetResponseExample(OpenApiOperation operation, string statusCode, string json)
    {
        if (operation.Responses is null)
        {
            return;
        }

        if (!operation.Responses.TryGetValue(statusCode, out var response) || response is null || response.Content is null)
        {
            return;
        }

        if (response.Content.TryGetValue("application/json", out var mediaType))
        {
            mediaType.Example = JsonNode.Parse(json);
        }
    }

    private const string CreateCheckoutRequestExample = """
        {
          "line_items": [
            {
              "item": {
                "id": "product_12345",
                "title": "Running Shoes"
              },
              "quantity": 1
            }
          ],
          "currency": "USD"
        }
        """;

    private const string CreateCheckoutResponseExample = """
        {
          "ucp": {
            "version": "2026-01-23",
            "capabilities": {
              "dev.ucp.shopping.checkout": [
                {
                  "version": "2026-01-23"
                }
              ],
              "dev.ucp.shopping.fulfillment": [
                {
                  "version": "2026-01-23",
                  "extends": "dev.ucp.shopping.checkout"
                }
              ]
            }
          },
          "id": "gid://merchant.example.com/Checkout/session_abc123",
          "status": "incomplete",
          "messages": [
            {
              "type": "error",
              "code": "missing",
              "path": "$.buyer",
              "content_type": "plain",
              "content": "Buyer information is required for checkout",
              "severity": "recoverable"
            }
          ],
          "currency": "USD",
          "line_items": [
            {
              "id": "line_1",
              "item": {
                "id": "product_12345",
                "title": "Running Shoes",
                "price": 10000,
                "image_url": "https://merchant.example.com/images/product_12345.png"
              },
              "quantity": 1,
              "totals": [
                {
                  "type": "subtotal",
                  "display_text": null,
                  "amount": 10000
                },
                {
                  "type": "total",
                  "display_text": null,
                  "amount": 10000
                }
              ]
            }
          ],
          "totals": [
            {
              "type": "subtotal",
              "display_text": null,
              "amount": 10000
            },
            {
              "type": "fulfillment",
              "display_text": null,
              "amount": 0
            },
            {
              "type": "tax",
              "display_text": null,
              "amount": 0
            },
            {
              "type": "total",
              "display_text": null,
              "amount": 10000
            }
          ],
          "links": [
            {
              "type": "terms_of_service",
              "url": "https://m.com/terms",
              "title": "Terms of Service"
            },
            {
              "type": "privacy_policy",
              "url": "https://m.com/privacy",
              "title": "Privacy Policy"
            }
          ]
        }
        """;

    private const string GetCheckoutResponseExample = """
        {
          "id": "gid://merchant.example.com/Checkout/session_abc123",
          "status": "incomplete",
          "currency": "USD"
        }
        """;

    private const string UpdateCheckoutRequestExample = """
        {
          "id": "gid://merchant.example.com/Checkout/session_abc123",
          "buyer": {
            "first_name": "John",
            "last_name": "Doe",
            "email": "john@example.com"
          },
          "fulfillment": {
            "methods": [
              {
                "type": "shipping",
                "destinations": [
                  {
                    "id": "dest_1",
                    "postal_code": "94043",
                    "country": "US",
                    "address_locality": "Mountain View",
                    "address_region": "CA"
                  }
                ],
                "selected_destination_id": "dest_1"
              }
            ]
          },
          "payment": {
            "selected_instrument_id": "pi_gpay_5678",
            "instruments": [
              {
                "id": "pi_gpay_5678",
                "handler_id": "gpay",
                "type": "card",
                "brand": "mastercard",
                "last_digits": "5678",
                "rich_text_description": "Google Pay •••• 5678"
              }
            ]
          }
        }
        """;

    private const string UpdateCheckoutResponseExample = """
        {
          "id": "gid://merchant.example.com/Checkout/session_abc123",
          "totals": [
            { "type": "subtotal", "amount": 10000 },
            { "type": "shipping", "display_text": "Ground Shipping", "amount": 500 },
            { "type": "tax", "amount": 850 },
            { "type": "total", "amount": 11350 }
          ],
          "fulfillment": {
            "methods": [
              {
                "id": "method_shipping",
                "type": "shipping",
                "line_item_ids": ["line_1"],
                "selected_destination_id": "dest_1",
                "destinations": [
                  {
                    "id": "dest_1",
                    "postal_code": "94043",
                    "country": "US",
                    "address_locality": "Mountain View",
                    "address_region": "CA"
                  }
                ],
                "groups": [
                  {
                    "id": "group_1",
                    "line_item_ids": ["line_1"],
                    "selected_option_id": "ship_ground",
                    "options": [
                      {
                        "id": "ship_ground",
                        "title": "Ground (3-5 days)",
                        "totals": [{ "type": "total", "amount": 500 }]
                      },
                      {
                        "id": "ship_express",
                        "title": "Express (1-2 days)",
                        "totals": [{ "type": "total", "amount": 1500 }]
                      }
                    ]
                  }
                ]
              }
            ]
          }
        }
        """;

    private const string CompleteCheckoutRequestExample = """
        {
          "payment": {
            "instruments": [
              {
                "id": "pi_gpay_5678",
                "handler_id": "gpay",
                "type": "card",
                "credential": {
                  "token": "encrypted_google_pay_token",
                  "type": "token"
                },
                "selected": true
              }
            ]
          }
        }
        """;

    private const string CompleteCheckoutResponseExample = """
        {
          "ucp": {
            "version": "2026-01-11"
          },
          "id": "gid://merchant.example.com/Checkout/session_abc123",
          "status": "completed",
          "order": {
            "id": "gid://merchant.example.com/Order/789",
            "permalink_url": "https://merchant.example.com/orders/789"
          }
        }
        """;

    private const string CancelCheckoutResponseExample = """
        {
          "id": "gid://merchant.example.com/Checkout/session_abc123",
          "status": "canceled"
        }
        """;
}
