using MockZStore.BuildingBlocks.Abstractions.Cqrs;
using MockZStore.BuildingBlocks.Abstractions.Models;
using MockZStore.BuildingBlocks.Abstractions.Notifications;
using MockZStore.Modules.Identity.Service.Repositories;
using MockZStore.Modules.Identity.Templates;

namespace MockZStore.Modules.Identity.Service.Features.CreateEmployee
{
    public class CreateEmployeeCommandHandler : ICommandHandler<CreateEmployeeCommand, CreateEmployeeResponseDto>
    {
        private readonly INotificationSender<EmailNotificationRequest> _notificationSender;
        private readonly ITemplateRenderer _templateRenderer;
        private readonly IUserServiceRepository _userServiceRepository;

        public CreateEmployeeCommandHandler
        (
            INotificationSender<EmailNotificationRequest> notificationSender,
            ITemplateRenderer templateRenderer,
            IUserServiceRepository userServiceRepository
        )
        {
            _notificationSender = notificationSender;
            _templateRenderer = templateRenderer;
            _userServiceRepository = userServiceRepository;
        }
        public async Task<CreateEmployeeResponseDto> HandleAsync(CreateEmployeeCommand command, CancellationToken cancellationToken = default)
        {
            if (command is null)
            {
                throw new ArgumentNullException(nameof(command));
            }

            var userCreated = await _userServiceRepository.CreateUserAsync(new Models.CreateUserRequest
            {
                Email = command.Email,
                Password = command.Password,
                DateOfBirth = command.DateOfBirth is null ? throw new ArgumentNullException(nameof(command.DateOfBirth)) : DateOnly.FromDateTime(command.DateOfBirth.Value),
                FirstName = command.FirstName,
                LastName = command.LastName,
                Gender = Convert.ToInt32(command.Gender),
                PhoneNumber = command.PhoneNumber,
                UserName = command.Email

            });

            var template = await _templateRenderer.RenderTemplateAsync(IdentityTemplateConstants.EmployeeWelcomeTemplate, new BaseViewModel
            {
                Title = "Account Created Successfully",
                RecipientName = userCreated?.FirstName!,
            });

            //TODO: send email via message broker instead of direct call to notification service
            await _notificationSender.SendAsync(new EmailNotificationRequest
            {
                Recipient = userCreated?.Email!,
                Body = template,
                Subject = "Account Created",
                

            });

            return new CreateEmployeeResponseDto(userCreated?.UserId!, userCreated?.ProfileId!);
        }
    }
}
