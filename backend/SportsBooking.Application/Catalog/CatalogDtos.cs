using SportsBooking.Domain.Enums;

namespace SportsBooking.Application.Catalog;

public sealed record SportTypeDto(Guid Id, string Name, string? Description);

public sealed record SportCenterDto(
    Guid Id,
    string Name,
    string City,
    string Address,
    string? Phone,
    string? Description,
    int HallCount);

public sealed record SportCenterDetailsDto(SportCenterDto Center, IReadOnlyList<HallDto> Halls);

public sealed record HallDto(
    Guid Id,
    string Name,
    HallType Type,
    int Capacity,
    decimal PricePerHour,
    string? Description,
    string? PhotoUrl,
    bool IsActive,
    Guid SportTypeId,
    string SportTypeName,
    Guid SportCenterId,
    string SportCenterName,
    string City,
    string Address);

public sealed record TrainerDto(
    Guid Id,
    string FullName,
    int ExperienceYears,
    string? Bio,
    string? PhotoUrl,
    Guid SportTypeId,
    string SportTypeName,
    int SectionCount);

public sealed record TrainerDetailsDto(TrainerDto Trainer, IReadOnlyList<SectionDto> Sections);

public sealed record SectionDto(
    Guid Id,
    string Name,
    string? Description,
    SkillLevel Level,
    AgeCategory AgeCategory,
    int MaxParticipants,
    decimal PricePerVisit,
    bool IsActive,
    Guid SportTypeId,
    string SportTypeName,
    Guid HallId,
    string HallName,
    Guid SportCenterId,
    string SportCenterName,
    Guid? TrainerId,
    string? TrainerName,
    DateTime? NextSlotAt);

public sealed record SectionDetailsDto(SectionDto Section, IReadOnlyList<TimeSlotDto> UpcomingSlots);

public sealed record TimeSlotDto(
    Guid Id,
    DateTime StartsAt,
    DateTime EndsAt,
    BookingType Type,
    decimal Price,
    int Capacity,
    int BookedCount,
    int FreePlaces,
    Guid HallId,
    string HallName,
    HallType HallType,
    Guid SportCenterId,
    string SportCenterName,
    Guid SportTypeId,
    string SportTypeName,
    Guid? SectionId,
    string? SectionName,
    string? TrainerName);

public sealed record CatalogFiltersDto(
    IReadOnlyList<SportTypeDto> SportTypes,
    IReadOnlyList<string> Cities,
    IReadOnlyList<SkillLevel> Levels,
    IReadOnlyList<AgeCategory> AgeCategories,
    IReadOnlyList<HallType> HallTypes);

public sealed record GeneratedSlotsDto(int Created, int Skipped, IReadOnlyList<TimeSlotDto> Slots);
