using SportsBooking.Application.Notifications;
using SportsBooking.Domain.Entities;
using SportsBooking.Domain.Enums;
using SportsBooking.Tests.Support;

namespace SportsBooking.Tests.Notifications;

public class NotificationTemplateTests
{
    private static readonly DateTime Now = new(2026, 12, 18, 10, 0, 0, DateTimeKind.Utc);

    private sealed class RecordingChannel : INotificationDeliveryChannel
    {
        public List<(string Email, string Title)> Delivered { get; } = [];

        public Task DeliverAsync(NotificationRecipient recipient, Notification notification, CancellationToken cancellationToken = default)
        {
            Delivered.Add((recipient.Email, notification.Title));
            return Task.CompletedTask;
        }
    }

    private sealed class GreetingTemplate(NotificationTemplateServices services, IReadOnlyList<NotificationRecipient> recipients)
        : NotificationTemplate<string>(services)
    {
        public List<string> Steps { get; } = [];

        protected override NotificationType Type => NotificationType.Announcement;

        protected override Task<IReadOnlyList<NotificationRecipient>> ResolveRecipientsAsync(string context, CancellationToken cancellationToken)
        {
            Steps.Add("recipients");
            return Task.FromResult(recipients);
        }

        protected override string BuildTitle(string context)
        {
            Steps.Add("title");
            return $"Hello {context}";
        }

        protected override string BuildMessage(NotificationRecipient recipient, string context) => $"Dear {recipient.FullName}";

        protected override Task<bool> ShouldNotifyAsync(NotificationRecipient recipient, string context, CancellationToken cancellationToken) =>
            Task.FromResult(!recipient.Email.StartsWith("skip", StringComparison.Ordinal));
    }

    [Fact]
    public async Task SendAsync_RunsStepsInOrder_StoresAndDeliversToAllowedRecipients()
    {
        var repository = new InMemoryRepository<Notification>();
        var channel = new RecordingChannel();
        var services = new NotificationTemplateServices(repository, [channel], new FakeClock(Now));
        var template = new GreetingTemplate(services,
        [
            new(Guid.NewGuid(), "Anna", "anna@test.com"),
            new(Guid.NewGuid(), "Skip", "skip@test.com"),
            new(Guid.NewGuid(), "Ivan", "ivan@test.com")
        ]);

        var sent = await template.SendAsync("world");

        Assert.Equal(2, sent);
        Assert.Equal(["recipients", "title"], template.Steps);
        Assert.Equal(["Dear Anna", "Dear Ivan"], repository.Items.Select(n => n.Message));
        Assert.All(repository.Items, n => Assert.Equal(Now, n.CreatedAt));
        Assert.Equal([("anna@test.com", "Hello world"), ("ivan@test.com", "Hello world")], channel.Delivered);
    }

    [Fact]
    public void FormatLocal_UsesConfiguredTimeZone()
    {
        var services = new NotificationTemplateServices(new InMemoryRepository<Notification>(), [], new FakeClock(Now));

        Assert.Equal("18.12.2026 12:00", services.FormatLocal(Now));
    }
}
