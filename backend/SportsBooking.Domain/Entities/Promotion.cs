using SportsBooking.Domain.Common;
using SportsBooking.Domain.Events;

namespace SportsBooking.Domain.Entities;

public class Promotion : AggregateRoot
{
    private Promotion()
    {
    }

    public Promotion(string title, string description, int discountPercent, DateTime startsAt, DateTime endsAt, Guid? sportTypeId = null)
    {
        Update(title, description, discountPercent, startsAt, endsAt, sportTypeId);
        IsActive = true;
        AddDomainEvent(new PromotionStartedEvent(Id, Title, DiscountPercent));
    }

    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public int DiscountPercent { get; private set; }
    public DateTime StartsAt { get; private set; }
    public DateTime EndsAt { get; private set; }
    public Guid? SportTypeId { get; private set; }
    public bool IsActive { get; private set; }

    public SportType? SportType { get; private set; }

    public void Update(string title, string description, int discountPercent, DateTime startsAt, DateTime endsAt, Guid? sportTypeId)
    {
        if (discountPercent is < 1 or > 100)
        {
            throw new DomainException("Discount must be between 1 and 100 percent.");
        }

        Guard.Range(startsAt, endsAt, "Promotion");
        Title = Guard.NotEmpty(title, nameof(Title));
        Description = Guard.NotEmpty(description, nameof(Description));
        DiscountPercent = discountPercent;
        StartsAt = startsAt;
        EndsAt = endsAt;
        SportTypeId = sportTypeId;
    }

    public bool IsApplicable(DateTime moment, Guid sportTypeId) =>
        IsActive
        && moment >= StartsAt
        && moment <= EndsAt
        && (SportTypeId is null || SportTypeId == sportTypeId);

    public decimal DiscountFor(decimal price) => Math.Round(price * DiscountPercent / 100m, 2);

    public void Deactivate() => IsActive = false;

    public void Activate() => IsActive = true;
}
