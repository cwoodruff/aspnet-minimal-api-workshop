using System.Threading.Channels;

namespace Roastery.Api.Background;

public record OrderReadyMessage(int OrderId, string CustomerEmail);

/// <summary>Consumes order-ready messages off the request path and "notifies" the customer.</summary>
public class OrderReadyNotifier(Channel<OrderReadyMessage> channel, ILogger<OrderReadyNotifier> log)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var message in channel.Reader.ReadAllAsync(stoppingToken))
        {
            try
            {
                log.LogInformation("Order {OrderId} is ready; notifying {Email}",
                    message.OrderId, message.CustomerEmail);
                await Task.Delay(500, stoppingToken); // stand-in for a real notification send
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                // A background service that lets an exception escape stops the host. Never let one out.
                log.LogError(ex, "Failed to notify for order {OrderId}", message.OrderId);
            }
        }
    }
}
