namespace SportsBooking.Application.Payments;

public sealed record PaymentCharge(Guid PaymentId, decimal Amount, string Description, string CardToken);

public sealed record PaymentGatewayResult(bool Succeeded, string Provider, string? TransactionId, string? ErrorCode, string? ErrorMessage)
{
    public static PaymentGatewayResult Success(string provider, string transactionId) => new(true, provider, transactionId, null, null);

    public static PaymentGatewayResult Failure(string provider, string code, string message) => new(false, provider, null, code, message);
}

public interface IPaymentGateway
{
    Task<PaymentGatewayResult> ChargeAsync(PaymentCharge charge, CancellationToken cancellationToken = default);
    Task<PaymentGatewayResult> RefundAsync(string transactionId, decimal amount, CancellationToken cancellationToken = default);
}
