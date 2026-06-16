namespace MockZStore.BuildingBlocks.Abstractions.Notifications
{
    public interface INotificationSender<T> where T : NotificationRequest
    {
        Task SendAsync(T notificationRequest);
    }
}
