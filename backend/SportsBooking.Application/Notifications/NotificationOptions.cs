using System.ComponentModel.DataAnnotations;

namespace SportsBooking.Application.Notifications;

public class NotificationOptions
{
    public const string SectionName = "Notifications";

    [Range(1, 168)]
    public int ReminderHoursBefore { get; set; } = 24;

    [Range(1, 1440)]
    public int ReminderIntervalMinutes { get; set; } = 10;

    public bool ReminderWorkerEnabled { get; set; } = true;
}
