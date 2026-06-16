using Microsoft.Extensions.Configuration;
using MockZStore.BuildingBlocks.Abstractions.Cqrs;
using MockZStore.BuildingBlocks.Abstractions.Notifications;
using MockZStore.Modules.Identity.Service.Repositories;
using MockZStore.Modules.Identity.Templates;
using MockZStore.Modules.Identity.Templates.Models;

namespace MockZStore.Modules.Identity.Service.Features.SwitchEmployee
{
    public class SwitchEmployeeCommandHandler : ICommandHandler<SwitchEmployeeCommand, bool>
    {
        private readonly INotificationSender<EmailNotificationRequest> _notificationSender;
        private readonly ITemplateRenderer _templateRenderer;
        private readonly IAuthRepository _authRepository;
        private readonly IConfiguration _configuration;

        public SwitchEmployeeCommandHandler
        (
            INotificationSender<EmailNotificationRequest> notificationSender,
            ITemplateRenderer templateRenderer,
            IAuthRepository authRepository,
            IConfiguration configuration
        )
        {
            _notificationSender = notificationSender;
            _templateRenderer = templateRenderer;
            _authRepository = authRepository;
            _configuration = configuration;
        }
        public async Task<bool> HandleAsync(SwitchEmployeeCommand command, CancellationToken cancellationToken = default)
        {
            var result = await _authRepository.SwitchUserStatusAsync(command.UserId, command.Status);

            var template = await _templateRenderer.RenderTemplateAsync(IdentityTemplateConstants.EmployeeRequestResetPassword, new EmployeeSwitchStatusModel
            {
                Title = command.Status ? "Account Activated" : "Account Deactivated",
                RecipientName = result.FirstName!,
                PortalUrl = _configuration?.GetSection("Portal")["PortalUrl"]?.ToString()!,
                IsActive = command.Status
            });

            //TODO: send email via message broker instead of direct call to notification service
            await _notificationSender.SendAsync(new EmailNotificationRequest
            {
                Recipient = result.Email!,
                Body = template,
                Subject = "Account Status",

            });

            return result != null;
        }
    }
}
