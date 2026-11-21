using SportsBooking.Domain.Enums;

namespace SportsBooking.Application.Catalog;

public sealed record HallFilter
{
    public Guid? SportTypeId { get; init; }
    public Guid? SportCenterId { get; init; }
    public HallType? Type { get; init; }
    public string? City { get; init; }
    public bool IncludeInactive { get; init; }
}

public sealed record TrainerFilter
{
    public Guid? SportTypeId { get; init; }
    public string? Search { get; init; }
}

public sealed record SectionFilter
{
    public Guid? SportTypeId { get; init; }
    public SkillLevel? Level { get; init; }
    public AgeCategory? AgeCategory { get; init; }
    public Guid? SportCenterId { get; init; }
    public Guid? TrainerId { get; init; }
    public string? City { get; init; }
    public string? Search { get; init; }
    public bool IncludeInactive { get; init; }
}

public sealed record TimeSlotFilter
{
    public Guid? HallId { get; init; }
    public Guid? SectionId { get; init; }
    public Guid? SportTypeId { get; init; }
    public Guid? SportCenterId { get; init; }
    public BookingType? Type { get; init; }
    public DateTime? From { get; init; }
    public DateTime? To { get; init; }
    public bool OnlyAvailable { get; init; }
    public bool IncludeInactive { get; init; }
}
