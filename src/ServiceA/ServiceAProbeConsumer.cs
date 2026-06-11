using MassTransit;
using Transaction.Contracts;

namespace ServiceA;

public sealed class ServiceAProbeConsumer(ILogger<ServiceAProbeConsumer> logger)
    : IConsumer<ServiceAProbeRequested>
{
    public Task Consume(ConsumeContext<ServiceAProbeRequested> context)
    {
        logger.LogInformation("Service A async step completed for transaction {TransactionId}", context.Message.TransactionId);

        return context.RespondAsync(new ServiceAProbeCompleted(
            context.Message.TransactionId,
            Success: true,
            Note: "Service A state has been written"));
    }
}
