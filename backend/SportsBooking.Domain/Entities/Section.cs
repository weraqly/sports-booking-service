using SportsBooking.Domain.Common;
using SportsBooking.Domain.Enums;
using SportsBooking.Domain.Events;

namespace SportsBooking.Domain.Entities;

public class Section : AggregateRoot
{
    private Section()
    {
    }

    public Section(
        Guid sportTypeId,
        Guid hallId,
        Guid? trainerId,
        string name,
        SkillLevel level,
        AgeCategory ageCategory,
        int maxParticipants,
        decimal pricePerVisit,
        string? description = null)
    {
        Update(sportTypeId, hallId, trainerId, name, level, ageCategory, maxParticipants, pricePerVisit, description);
        IsActive = true;
        AddDomainEvent(new SectionCreatedEvent(Id, Name, SportTypeId));
    }

    public Guid SportTypeId { get; private set; }
    public Guid HallId { get; private set; }
    public Guid? TrainerId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public SkillLevel Level { get; private set; }
    public AgeCategory AgeCategory { get; private set; }
    public int MaxParticipants { get; private set; }
    public decimal PricePerVisit { get; private set; }
    public bool IsActive { get; private set; }

    public SportType? SportType { get; private set; }
    public Hall? Hall { get; private set; }
    public Trainer? Trainer { get; private set; }
    public ICollection<TimeSlot> TimeSlots { get; private set; } = [];

    public void Update(
        Guid sportTypeId,
        Guid hallId,
        Guid? trainerId,
        string name,
        SkillLevel level,
        AgeCategory ageCategory,
        int maxParticipants,
        decimal pricePerVisit,
        string? description)
    {
        SportTypeId = sportTypeId;
        HallId = hallId;
        TrainerId = trainerId;
        Name = Guard.NotEmpty(name, nameof(Name));
        Level = level;
        AgeCategory = ageCategory;
        MaxParticipants = Guard.Positive(maxParticipants, nameof(MaxParticipants));
        PricePerVisit = Guard.NotNegative(pricePerVisit, nameof(PricePerVisit));
        Description = description;
    }

    public void Activate() => IsActive = true;

    public void Deactivate() => IsActive = false;
}
