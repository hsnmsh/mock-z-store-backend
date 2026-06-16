using MockZStore.BuildingBlocks.Abstractions.Cqrs;
using MockZStore.Modules.Identity.Service.Repositories;

namespace MockZStore.Modules.Identity.Service.Features.AssignRoles
{
    public class AssignRolesCommandHandler : ICommandHandler<AssignRolesCommand, bool>
    {
        private readonly IAuthRepository _authRepository;

        public AssignRolesCommandHandler(IAuthRepository authRepository)
        {
            _authRepository = authRepository;
        }

        public async Task<bool> HandleAsync(AssignRolesCommand command, CancellationToken cancellationToken = default)
        {
            var result = await _authRepository.AssignRolesAsync(command.UserId, command.Roles);

            return result;
        }
    }
}
