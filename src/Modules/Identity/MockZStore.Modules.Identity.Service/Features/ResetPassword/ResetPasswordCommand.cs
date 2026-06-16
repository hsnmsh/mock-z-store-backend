using MockZStore.BuildingBlocks.Abstractions.Cqrs;

namespace MockZStore.Modules.Identity.Service.Features.ResetPassword
{
    public record ResetPasswordCommand : ICommand<bool>
    {
        public required string Token { get; set; }

        public required string UserId { get; set; }

        public required string NewPassword { get; set; }

        public required string ConfirmPassword { get; set; }

    }
}
