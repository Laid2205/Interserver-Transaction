namespace Transaction.Contracts;

public sealed record ServiceAProbeRequested(Guid TransactionId);

public sealed record ServiceAProbeCompleted(Guid TransactionId, bool Success, string Note);

public sealed record ServiceBProbeRequested(Guid TransactionId);

public sealed record ServiceBProbeCompleted(Guid TransactionId, bool Success, string Note);

public sealed record TransactionResult(
    Guid TransactionId,
    bool ServiceAOk,
    bool ServiceBOk,
    bool ServiceCOk,
    bool Success,
    string Message);
