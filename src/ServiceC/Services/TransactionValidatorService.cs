using Grpc.Core;
using Transaction.Grpc;

namespace ServiceC.Services;

public sealed class TransactionValidatorService(ILogger<TransactionValidatorService> logger)
    : TransactionValidator.TransactionValidatorBase
{
    public override Task<ValidateTransactionResponse> Validate(
        ValidateTransactionRequest request,
        ServerCallContext context)
    {
        var success = request.ServiceAOk && request.ServiceBOk;

        logger.LogInformation(
            "Service C validated transaction {TransactionId}: {Success}",
            request.TransactionId,
            success);

        return Task.FromResult(new ValidateTransactionResponse
        {
            Success = success,
            Message = success
                ? "Transaction completed through services A, B and C"
                : "Transaction failed before final validation"
        });
    }
}
