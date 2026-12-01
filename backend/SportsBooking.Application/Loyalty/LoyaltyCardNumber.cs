namespace SportsBooking.Application.Loyalty;

public static class LoyaltyCardNumber
{
    public static string Generate() =>
        $"SB-{Random.Shared.Next(1000, 10000)}-{Random.Shared.Next(1000, 10000)}-{Random.Shared.Next(1000, 10000)}";
}
