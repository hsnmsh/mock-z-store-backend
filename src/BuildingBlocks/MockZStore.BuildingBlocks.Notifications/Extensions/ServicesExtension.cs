using Microsoft.Extensions.DependencyInjection;
using MockZStore.BuildingBlocks.Abstractions.Notifications;
using MockZStore.BuildingBlocks.Notifications.Notifications;

namespace MockZStore.BuildingBlocks.Notifications.Extensions
{
    public static class ServicesExtension
    {
        public static IServiceCollection AddEmailNotifications(this IServiceCollection services, EmailSettings emailSettings)
        {
            services.AddSingleton(emailSettings);
            services.AddScoped<INotificationSender<EmailNotificationRequest>, EmailNotificationSender>();
            return services;
        }
    }
}
