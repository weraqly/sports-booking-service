using System.ComponentModel.DataAnnotations;

namespace SportsBooking.Application.Loyalty;

public class LoyaltyOptions
{
    public const string SectionName = "Loyalty";

    [Range(0, 10_000)]
    public int WelcomeBonus { get; set; } = 50;

    [Range(1, 1_000_000)]
    public int PremiumThreshold { get; set; } = 500;

    [Range(0, 100)]
    public int MaxBonusSharePercent { get; set; } = 50;
}
