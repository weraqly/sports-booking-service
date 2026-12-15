using SportsBooking.Domain.Common;

namespace SportsBooking.Tests.Domain;

public class GuardTests
{
    [Fact]
    public void NotEmpty_TrimsValue_AndRejectsBlank()
    {
        Assert.Equal("Йога", Guard.NotEmpty("  Йога ", "Name"));
        Assert.Throws<DomainException>(() => Guard.NotEmpty(null, "Name"));
        var exception = Assert.Throws<DomainException>(() => Guard.NotEmpty("   ", "Name"));
        Assert.Contains("Name", exception.Message);
    }

    [Fact]
    public void Numbers_AreValidated()
    {
        Assert.Equal(0m, Guard.NotNegative(0m, "Price"));
        Assert.Throws<DomainException>(() => Guard.NotNegative(-0.01m, "Price"));
        Assert.Equal(1, Guard.Positive(1, "Capacity"));
        Assert.Throws<DomainException>(() => Guard.Positive(0, "Capacity"));
    }

    [Fact]
    public void Range_RequiresEndAfterStart()
    {
        var start = new DateTime(2026, 12, 20, 10, 0, 0, DateTimeKind.Utc);

        Guard.Range(start, start.AddMinutes(1), "Slot");
        Assert.Throws<DomainException>(() => Guard.Range(start, start, "Slot"));
        Assert.Throws<DomainException>(() => Guard.Range(start, start.AddMinutes(-1), "Slot"));
    }
}
