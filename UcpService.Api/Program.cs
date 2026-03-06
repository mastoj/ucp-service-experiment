

using Marten;
using Scalar.AspNetCore;
using UcpService.Api.CheckoutSession;

var builder = WebApplication.CreateBuilder(args);
// Add scalar endpoints for checkout sessions

builder.AddServiceDefaults();

builder.Services.AddMarten(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("ucpdb")
        ?? throw new InvalidOperationException("Connection string 'ucpdb' is not configured.");

    options.Connection(connectionString);
    options.DatabaseSchemaName = "ucp";
    options.AutoCreateSchemaObjects = JasperFx.AutoCreate.CreateOrUpdate;
})
    .UseLightweightSessions();

builder.Services.AddSingleton<ICheckoutSessionService, CheckoutSessionService>();

builder.Services.AddOpenApi(options =>
{
    options.AddOperationTransformer(CheckoutSessionOpenApiExamples.AddExamplesAsync);
});

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.MapOpenApi();
app.MapScalarApiReference();

app.MapCheckoutSessionEndpoints(); // Map the checkout session endpoints defined in the CheckoutSessionEndpoints class

app.Run();
