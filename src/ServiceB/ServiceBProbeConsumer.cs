using MassTransit;
using Transaction.Contracts;

namespace ServiceB;

public sealed class ServiceBProbeConsumer(ILogger<ServiceBProbeConsumer> logger)
    : IConsumer<ServiceBProbeRequested>
{
    public Task Consume(ConsumeContext<ServiceBProbeRequested> context)
    {
        logger.LogInformation("Service B async step completed for transaction {TransactionId}", context.Message.TransactionId);

        return context.RespondAsync(new ServiceBProbeCompleted(
            context.Message.TransactionId,
            Success: true,
            Note: "Service B state has been written"));
    }
}
