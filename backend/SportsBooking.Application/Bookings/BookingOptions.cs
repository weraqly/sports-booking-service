using System.ComponentModel.DataAnnotations;

namespace SportsBooking.Application.Bookings;

public class BookingOptions
{
    public const string SectionName = "Booking";

    [Range(0, 168)]
    public int CancellationDeadlineHours { get; set; } = 2;

    [Range(1, 1440)]
    public int PendingExpirationMinutes { get; set; } = 30;

    [Range(1, 20)]
    public int MaxActiveBookingsPerDay { get; set; } = 3;

    [Range(1, 1440)]
    public int LifecycleIntervalMinutes { get; set; } = 5;
}
