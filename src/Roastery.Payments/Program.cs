// Roastery.Payments: a deliberately unreliable fake payment provider.
// It fails a configurable fraction of requests with 503 so that Module 4
// has something real for the resilience handler to retry against.

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();
var app = builder.Build();
app.MapDefaultEndpoints();

var failureRate = app.Configuration.GetValue("Payments:FailureRate", 0.3);
var random = new Random();

app.MapGet("/health", () => "Healthy");

app.MapPost("/charge", (ChargeRequest request, ILogger<Program> log) =>
{
    if (random.NextDouble() < failureRate)
    {
        log.LogWarning("Simulated failure charging {Amount:C}", request.Amount);
        return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
    }

    var receipt = new ChargeReceipt(Guid.NewGuid().ToString("N"), request.Amount, DateTimeOffset.UtcNow);
    log.LogInformation("Charged {Amount:C}, receipt {Receipt}", request.Amount, receipt.ReceiptId);
    return Results.Ok(receipt);
});

app.Run();

record ChargeRequest(decimal Amount, string Currency = "USD");
record ChargeReceipt(string ReceiptId, decimal Amount, DateTimeOffset ChargedAt);
