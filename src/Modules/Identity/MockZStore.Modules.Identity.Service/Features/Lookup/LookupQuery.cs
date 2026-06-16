using MockZStore.BuildingBlocks.Abstractions.Cqrs;
using MockZStore.Modules.Identity.Service.Features.QueryResponses;

namespace MockZStore.Modules.Identity.Service.Features.Lookup
{
    public record LookupQuery : IQuery<LookupResponseDto>
    {
        public required string LookupType { get; set; }
    }

}
