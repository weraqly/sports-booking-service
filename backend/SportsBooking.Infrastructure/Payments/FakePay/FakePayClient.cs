using System.Collections.Concurrent;

namespace SportsBooking.Infrastructure.Payments.FakePay;

public sealed class FakePayChargeResponse
{
    public required string Id { get; init; }
    public required string State { get; init; }
    public string? DeclineCode { get; init; }
    public string? DeclineMessage { get; init; }
    public long AmountMinor { get; init; }
    public string Currency { get; init; } = "UAH";
}

public sealed class FakePayClient
{
    public const string StateSucceeded = "succeeded";
    public const string StateDeclined = "declined";
    public const string StateRefunded = "refunded";

    private static readonly IReadOnlyDictionary<string, (string Code, string Message)> DeclinedTokens =
        new Dictionary<string, (string, string)>
        {
            ["tok_declined"] = ("card_declined", "The card was declined."),
            ["tok_insufficient_funds"] = ("insufficient_funds", "The card has insufficient funds."),
            ["tok_expired"] = ("expired_card", "The card has expired.")
        };

    private readonly ConcurrentDictionary<string, FakePayChargeResponse> _charges = new();

    public FakePayChargeResponse CreateCharge(long amountMinor, string currency, string sourceToken, string reference)
    {
        var id = $"fp_ch_{Guid.NewGuid():N}";

        if (!sourceToken.StartsWith("tok_", StringComparison.Ordinal))
        {
            return Declined(id, amountMinor, currency, "invalid_token", "The payment token is invalid.");
        }

        if (DeclinedTokens.TryGetValue(sourceToken, out var decline))
        {
            return Declined(id, amountMinor, currency, decline.Code, decline.Message);
        }

        var charge = new FakePayChargeResponse { Id = id, State = StateSucceeded, AmountMinor = amountMinor, Currency = currency };
        _charges[id] = charge;
        return charge;
    }

    public FakePayChargeResponse Refund(string chargeId, long amountMinor)
    {
        if (!_charges.TryGetValue(chargeId, out var charge) || charge.State != StateSucceeded || amountMinor > charge.AmountMinor)
        {
            return Declined(chargeId, amountMinor, charge?.Currency ?? "UAH", "refund_failed", "The charge cannot be refunded.");
        }

        var refunded = new FakePayChargeResponse { Id = chargeId, State = StateRefunded, AmountMinor = amountMinor, Currency = charge.Currency };
        _charges[chargeId] = refunded;
        return refunded;
    }

    private static FakePayChargeResponse Declined(string id, long amountMinor, string currency, string code, string message) =>
        new() { Id = id, State = StateDeclined, DeclineCode = code, DeclineMessage = message, AmountMinor = amountMinor, Currency = currency };
}
