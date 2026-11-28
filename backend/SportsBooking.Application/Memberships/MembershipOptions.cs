using System.ComponentModel.DataAnnotations;

namespace SportsBooking.Application.Memberships;

public class MembershipOptions
{
    public const string SectionName = "Memberships";

    [Required]
    public MembershipPlanOptions Single { get; set; } = new() { Title = "Разовий абонемент", Price = 250m, ValidDays = 30, Visits = 1 };

    [Required]
    public MembershipPlanOptions Monthly { get; set; } = new() { Title = "Місячний абонемент", Price = 1500m, ValidDays = 30 };

    [Required]
    public MembershipPlanOptions Corporate { get; set; } = new() { Title = "Корпоративний абонемент", Price = 1200m, ValidDays = 30 };
}

public class MembershipPlanOptions
{
    [Required]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Range(0, 1_000_000)]
    public decimal Price { get; set; }

    [Range(1, 366)]
    public int ValidDays { get; set; }

    [Range(1, 1000)]
    public int? Visits { get; set; }
}
