using Microsoft.Extensions.Options;
using SportsBooking.Application.Abstractions.Persistence;
using SportsBooking.Application.Abstractions.Time;
using SportsBooking.Application.Bookings;
using SportsBooking.Application.Notifications.Templates;

namespace SportsBooking.Application.Notifications;

public interface ITrainingReminderService
{
    Task<NotificationsSentDto> SendDueRemindersAsync(CancellationToken cancellationToken = default);
}

public class TrainingReminderService(
    IBookingRepository bookings,
    IBookingQueries queries,
    TrainingReminderNotification reminder,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock,
    IOptions<NotificationOptions> options) : ITrainingReminderService
{
    public async Task<NotificationsSentDto> SendDueRemindersAsync(CancellationToken cancellationToken = default)
    {
        var now = clock.UtcNow;
        var due = await bookings.ListConfirmedWithoutReminderStartingBetweenAsync(now, now.AddHours(options.Value.ReminderHoursBefore), cancellationToken);
        var sent = 0;

        foreach (var booking in due)
        {
            var dto = await queries.GetAsync(booking.Id, null, cancellationToken);
            sent += await reminder.SendAsync(new BookingNotificationContext(dto), cancellationToken);
            booking.MarkReminderSent(now);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return new NotificationsSentDto(sent);
    }
}
