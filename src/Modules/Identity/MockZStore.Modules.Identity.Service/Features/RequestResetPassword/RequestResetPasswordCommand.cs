using MockZStore.BuildingBlocks.Abstractions.Cqrs;

namespace MockZStore.Modules.Identity.Service.Features.RequestResetPassword
{
    public record RequestResetPasswordCommand : ICommand<bool>
    {
        public required string Email { get; set; }
    }
}
