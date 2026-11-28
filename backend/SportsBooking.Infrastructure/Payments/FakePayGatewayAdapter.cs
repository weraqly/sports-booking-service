using SportsBooking.Application.Payments;
using SportsBooking.Infrastructure.Payments.FakePay;

namespace SportsBooking.Infrastructure.Payments;

public sealed class FakePayGatewayAdapter(FakePayClient client) : IPaymentGateway
{
    public const string ProviderName = "FakePay";
    private const string Currency = "UAH";

    public Task<PaymentGatewayResult> ChargeAsync(PaymentCharge charge, CancellationToken cancellationToken = default)
    {
        var response = client.CreateCharge(ToMinorUnits(charge.Amount), Currency, charge.CardToken, charge.PaymentId.ToString());
        return Task.FromResult(Map(response, FakePayClient.StateSucceeded));
    }

    public Task<PaymentGatewayResult> RefundAsync(string transactionId, decimal amount, CancellationToken cancellationToken = default)
    {
        var response = client.Refund(transactionId, ToMinorUnits(amount));
        return Task.FromResult(Map(response, FakePayClient.StateRefunded));
    }

    private static long ToMinorUnits(decimal amount) => (long)Math.Round(amount * 100m, MidpointRounding.AwayFromZero);

    private static PaymentGatewayResult Map(FakePayChargeResponse response, string expectedState) =>
        response.State == expectedState
            ? PaymentGatewayResult.Success(ProviderName, response.Id)
            : PaymentGatewayResult.Failure(ProviderName, response.DeclineCode ?? "payment_declined", response.DeclineMessage ?? "The payment was declined.");
}
