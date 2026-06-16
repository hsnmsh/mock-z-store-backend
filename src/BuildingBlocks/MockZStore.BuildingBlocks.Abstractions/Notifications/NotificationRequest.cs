namespace MockZStore.BuildingBlocks.Abstractions.Notifications
{
    public abstract class NotificationRequest
    {
        public abstract NotificationType Type { get; }

        public string Recipient { get; set; } = default!;

        public Dictionary<string, object>? Data { get; set; }
    }
}
