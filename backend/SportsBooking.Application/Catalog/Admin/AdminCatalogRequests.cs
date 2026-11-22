using System.ComponentModel.DataAnnotations;
using SportsBooking.Domain.Enums;

namespace SportsBooking.Application.Catalog.Admin;

public sealed record SportTypeRequest(
    [Required, StringLength(100, MinimumLength = 2)] string Name,
    [StringLength(1000)] string? Description);

public sealed record SportCenterRequest(
    [Required, StringLength(150, MinimumLength = 2)] string Name,
    [Required, StringLength(100, MinimumLength = 2)] string City,
    [Required, StringLength(250, MinimumLength = 3)] string Address,
    [Phone, StringLength(30)] string? Phone,
    [StringLength(2000)] string? Description);

public sealed record CreateHallRequest(
    Guid SportCenterId,
    Guid SportTypeId,
    [Required, StringLength(150, MinimumLength = 2)] string Name,
    HallType Type,
    [Range(1, 1000)] int Capacity,
    [Range(0, 1_000_000)] decimal PricePerHour,
    [StringLength(2000)] string? Description,
    [Url, StringLength(500)] string? PhotoUrl);

public sealed record UpdateHallRequest(
    Guid SportTypeId,
    [Required, StringLength(150, MinimumLength = 2)] string Name,
    HallType Type,
    [Range(1, 1000)] int Capacity,
    [Range(0, 1_000_000)] decimal PricePerHour,
    [StringLength(2000)] string? Description,
    [Url, StringLength(500)] string? PhotoUrl,
    bool IsActive);

public sealed record TrainerRequest(
    Guid SportTypeId,
    [Required, StringLength(200, MinimumLength = 2)] string FullName,
    [Range(0, 70)] int ExperienceYears,
    [StringLength(2000)] string? Bio,
    [Url, StringLength(500)] string? PhotoUrl);

public sealed record SectionRequest(
    Guid SportTypeId,
    Guid HallId,
    Guid? TrainerId,
    [Required, StringLength(150, MinimumLength = 2)] string Name,
    SkillLevel Level,
    AgeCategory AgeCategory,
    [Range(1, 500)] int MaxParticipants,
    [Range(0, 1_000_000)] decimal PricePerVisit,
    [StringLength(2000)] string? Description,
    bool IsActive = true);

public sealed record CreateTimeSlotRequest(Guid? HallId, Guid? SectionId, DateTime StartsAt, DateTime EndsAt);

public sealed record RescheduleTimeSlotRequest(DateTime StartsAt, DateTime EndsAt);

public sealed record GenerateTimeSlotsRequest(
    Guid? HallId,
    Guid? SectionId,
    DateOnly FromDate,
    DateOnly ToDate,
    [Required, MinLength(1)] IReadOnlyList<DayOfWeek> DaysOfWeek,
    TimeOnly StartTime,
    [Range(15, 480)] int DurationMinutes);
