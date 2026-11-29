using SportsBooking.Application.Payments;
using SportsBooking.Infrastructure.Payments;
using SportsBooking.Infrastructure.Payments.FakePay;

namespace SportsBooking.Tests.Payments;

public class FakePayGatewayAdapterTests
{
    private readonly FakePayGatewayAdapter _gateway = new(new FakePayClient());

    [Fact]
    public async Task Charge_WithValidToken_SucceedsAndCanBeRefundedOnce()
    {
        var charge = await _gateway.ChargeAsync(new PaymentCharge(Guid.NewGuid(), 255.50m, "Test", "tok_visa"));

        Assert.True(charge.Succeeded);
        Assert.Equal(FakePayGatewayAdapter.ProviderName, charge.Provider);
        Assert.StartsWith("fp_ch_", charge.TransactionId);

        Assert.True((await _gateway.RefundAsync(charge.TransactionId!, 255.50m)).Succeeded);
        Assert.False((await _gateway.RefundAsync(charge.TransactionId!, 255.50m)).Succeeded);
    }

    [Theory]
    [InlineData("tok_declined", "card_declined")]
    [InlineData("tok_insufficient_funds", "insufficient_funds")]
    [InlineData("tok_expired", "expired_card")]
    [InlineData("4111111111111111", "invalid_token")]
    public async Task Charge_TranslatesDeclines(string token, string code)
    {
        var result = await _gateway.ChargeAsync(new PaymentCharge(Guid.NewGuid(), 100m, "Test", token));

        Assert.False(result.Succeeded);
        Assert.Equal(code, result.ErrorCode);
        Assert.Null(result.TransactionId);
    }

    [Fact]
    public async Task Refund_OfUnknownCharge_Fails()
    {
        var result = await _gateway.RefundAsync("fp_ch_unknown", 10m);

        Assert.Equal("refund_failed", result.ErrorCode);
    }
}
