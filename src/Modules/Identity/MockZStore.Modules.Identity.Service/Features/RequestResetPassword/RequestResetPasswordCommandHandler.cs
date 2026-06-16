using Microsoft.Extensions.Configuration;
using MockZStore.BuildingBlocks.Abstractions.Cqrs;
using MockZStore.BuildingBlocks.Abstractions.Notifications;
using MockZStore.Modules.Identity.Service.Repositories;
using MockZStore.Modules.Identity.Templates;
using MockZStore.Modules.Identity.Templates.Models;

namespace MockZStore.Modules.Identity.Service.Features.RequestResetPassword
{
    public class RequestResetPasswordCommandHandler : ICommandHandler<RequestResetPasswordCommand, bool>
    {
        private readonly INotificationSender<EmailNotificationRequest> _notificationSender;
        private readonly ITemplateRenderer _templateRenderer;
        private readonly IAuthRepository _authRepository;
        private readonly IConfiguration _configuration;

        public RequestResetPasswordCommandHandler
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
        public async Task<bool> HandleAsync(RequestResetPasswordCommand command, CancellationToken cancellationToken = default)
        {
            var result = await _authRepository.RequestResetPasswordLinkAsync(command.Email);

            var template = await _templateRenderer.RenderTemplateAsync(IdentityTemplateConstants.EmployeeRequestResetPassword, new EmployeeRequestResetPasswordModel
            {
                Title = "Reset Password",
                RecipientName = result.profile.FirstName!,
                ResetPasswordPageUrl = _configuration?.GetSection("Portal")["PortalUrl"]?.ToString()! + "/reset-password?token=" + result.token+"&user="+result.profile.UserId,
            });

            //TODO: send email via message broker instead of direct call to notification service
            await _notificationSender.SendAsync(new EmailNotificationRequest
            {
                Recipient = result.profile.Email!,
                Body = template,
                Subject = "Reset Password",

            });

            return !string.IsNullOrWhiteSpace(result.token);
        }
    }
}
