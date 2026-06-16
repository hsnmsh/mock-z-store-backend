using MockZStore.BuildingBlocks.Abstractions.Models;

namespace MockZStore.Modules.Identity.Service.Features.QueryResponses
{
    public record LookupResponseDto(IEnumerable<LookupDto<string>> Lookups);
}
