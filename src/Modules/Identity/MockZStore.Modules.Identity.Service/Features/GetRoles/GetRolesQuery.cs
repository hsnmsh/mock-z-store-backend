using MockZStore.BuildingBlocks.Abstractions.Cqrs;
using MockZStore.Modules.Identity.Service.Features.QueryResponses;

namespace MockZStore.Modules.Identity.Service.Features.GetRoles
{
    public record GetRolesQuery: IQuery<LookupResponseDto>
    {
    }
}
