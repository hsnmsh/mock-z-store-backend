namespace MockZStore.BuildingBlocks.Abstractions.Notifications
{
    public class EmailNotificationRequest : NotificationRequest
    {
        public override NotificationType Type => NotificationType.Email;

        public string From { get; set; } = default!;
        public IEnumerable<string> CC { get; set; } = default!;

        public IEnumerable<string> BCC { get; set; } = default!;

        public string Subject { get; set; } = string.Empty;

        public string Body { get; set; } = string.Empty;

    }
}
