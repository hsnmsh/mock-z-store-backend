using MockZStore.BuildingBlocks.Abstractions.Cqrs;
using MockZStore.Modules.Identity.Service.Repositories;

namespace MockZStore.Modules.Identity.Service.Features.ResetPassword
{
    public class ResetPasswordCommandHandler : ICommandHandler<ResetPasswordCommand, bool>
    {
        private readonly IAuthRepository _authRepository;

        public ResetPasswordCommandHandler(IAuthRepository authRepository)
        {
            _authRepository = authRepository;
        }

        public async Task<bool> HandleAsync(ResetPasswordCommand command, CancellationToken cancellationToken = default)
        {
            var result = await _authRepository.ResetPasswordAsync(command.UserId, command.Token, command.NewPassword);

            return result;
        }
    }
}
