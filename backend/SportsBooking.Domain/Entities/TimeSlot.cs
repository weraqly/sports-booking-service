using SportsBooking.Domain.Common;
using SportsBooking.Domain.Enums;

namespace SportsBooking.Domain.Entities;

public class TimeSlot : Entity
{
    private TimeSlot()
    {
    }

    private TimeSlot(Guid hallId, Guid? sectionId, DateTime startsAt, DateTime endsAt, int capacity, decimal price)
    {
        Guard.Range(startsAt, endsAt, "Time slot");
        HallId = hallId;
        SectionId = sectionId;
        StartsAt = startsAt;
        EndsAt = endsAt;
        Capacity = Guard.Positive(capacity, nameof(Capacity));
        Price = Guard.NotNegative(price, nameof(Price));
    }

    public Guid HallId { get; private set; }
    public Guid? SectionId { get; private set; }
    public DateTime StartsAt { get; private set; }
    public DateTime EndsAt { get; private set; }
    public int Capacity { get; private set; }
    public int BookedCount { get; private set; }
    public decimal Price { get; private set; }

    public Hall? Hall { get; private set; }
    public Section? Section { get; private set; }

    public BookingType BookingType => SectionId is null ? BookingType.Hall : BookingType.Section;
    public int FreePlaces => Capacity - BookedCount;
    public bool HasFreePlaces => FreePlaces > 0;

    public static TimeSlot ForHall(Hall hall, DateTime startsAt, DateTime endsAt)
    {
        var hours = (decimal)(endsAt - startsAt).TotalHours;
        return new TimeSlot(hall.Id, null, startsAt, endsAt, 1, Math.Round(hall.PricePerHour * hours, 2));
    }

    public static TimeSlot ForSection(Section section, DateTime startsAt, DateTime endsAt) =>
        new(section.HallId, section.Id, startsAt, endsAt, section.MaxParticipants, section.PricePerVisit);

    public bool IsInPast(DateTime now) => StartsAt <= now;

    public void Reserve()
    {
        if (!HasFreePlaces)
        {
            throw new DomainException("No free places left in this time slot.");
        }

        BookedCount++;
    }

    public void Release()
    {
        if (BookedCount > 0)
        {
            BookedCount--;
        }
    }

    public void Reschedule(DateTime startsAt, DateTime endsAt)
    {
        Guard.Range(startsAt, endsAt, "Time slot");
        StartsAt = startsAt;
        EndsAt = endsAt;
    }
}
