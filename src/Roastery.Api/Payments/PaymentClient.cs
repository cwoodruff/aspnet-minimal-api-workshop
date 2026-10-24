namespace Roastery.Api.Payments;

public record ChargeRequest(decimal Amount, string Currency = "USD");
public record ChargeReceipt(string ReceiptId, decimal Amount, DateTimeOffset ChargedAt);

public class PaymentDeclinedException(string reason) : Exception(reason);

/// <summary>Typed client for the (deliberately flaky) Roastery.Payments service.</summary>
public class PaymentClient(HttpClient http, ILogger<PaymentClient> log)
{
    // Virtual so tests can substitute a client that never calls the network.
    public virtual async Task<ChargeReceipt> ChargeAsync(decimal amount, CancellationToken ct)
    {
        var response = await http.PostAsJsonAsync("/charge", new ChargeRequest(amount), ct);
        if (!response.IsSuccessStatusCode)
        {
            log.LogError("Payment failed with {Status} after resilience pipeline", response.StatusCode);
            throw new PaymentDeclinedException($"Payment provider returned {(int)response.StatusCode}.");
        }
        return (await response.Content.ReadFromJsonAsync<ChargeReceipt>(cancellationToken: ct))!;
    }
}
