using MockZStore.BuildingBlocks.Abstractions.Cqrs;
using MockZStore.BuildingBlocks.Abstractions.Models;
using MockZStore.Modules.Identity.Service.Features.QueryResponses;
using MockZStore.Modules.Identity.Service.Repositories;

namespace MockZStore.Modules.Identity.Service.Features.GetRoles
{
    public class GetRolesQueryHandler : IQueryHandler<GetRolesQuery, LookupResponseDto>
    {
        private readonly IAuthRepository _authRepository;

        public GetRolesQueryHandler(IAuthRepository authRepository)
        {
            _authRepository = authRepository;
        }

        public async Task<LookupResponseDto> HandleAsync(GetRolesQuery query, CancellationToken cancellationToken = default)
        {
            var roles = await _authRepository.GetRolesAsync();

            return new LookupResponseDto(roles.Select(r => new LookupDto<string>(r.Id, r.Name!)));
           
        }
    }
}
