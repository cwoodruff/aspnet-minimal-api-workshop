using Roastery.Api.Payments;

namespace Roastery.Tests;

/// <summary>A payment client that never fails, so tests are deterministic.</summary>
public class AlwaysApprovePaymentClient() : PaymentClient(new HttpClient { BaseAddress = new Uri("http://payments.test") }, new Microsoft.Extensions.Logging.Abstractions.NullLogger<PaymentClient>())
{
    public override Task<ChargeReceipt> ChargeAsync(decimal amount, CancellationToken ct) =>
        Task.FromResult(new ChargeReceipt($"test-{Guid.NewGuid():N}", amount, DateTimeOffset.UtcNow));
}
