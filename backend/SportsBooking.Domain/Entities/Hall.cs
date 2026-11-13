using SportsBooking.Domain.Common;
using SportsBooking.Domain.Enums;

namespace SportsBooking.Domain.Entities;

public class Hall : Entity
{
    private Hall()
    {
    }

    public Hall(Guid sportCenterId, Guid sportTypeId, string name, HallType type, int capacity, decimal pricePerHour, string? description = null)
    {
        SportCenterId = sportCenterId;
        Update(sportTypeId, name, type, capacity, pricePerHour, description, null);
        IsActive = true;
    }

    public Guid SportCenterId { get; private set; }
    public Guid SportTypeId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public HallType Type { get; private set; }
    public int Capacity { get; private set; }
    public decimal PricePerHour { get; private set; }
    public string? Description { get; private set; }
    public string? PhotoUrl { get; private set; }
    public bool IsActive { get; private set; }

    public SportCenter? SportCenter { get; private set; }
    public SportType? SportType { get; private set; }
    public ICollection<Section> Sections { get; private set; } = [];
    public ICollection<TimeSlot> TimeSlots { get; private set; } = [];

    public bool IsPool => Type == HallType.Pool;

    public void Update(Guid sportTypeId, string name, HallType type, int capacity, decimal pricePerHour, string? description, string? photoUrl)
    {
        SportTypeId = sportTypeId;
        Name = Guard.NotEmpty(name, nameof(Name));
        Type = type;
        Capacity = Guard.Positive(capacity, nameof(Capacity));
        PricePerHour = Guard.NotNegative(pricePerHour, nameof(PricePerHour));
        Description = description;
        PhotoUrl = photoUrl;
    }

    public void Activate() => IsActive = true;

    public void Deactivate() => IsActive = false;
}
