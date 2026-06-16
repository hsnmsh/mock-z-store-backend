using MockZStore.BuildingBlocks.Abstractions.Cqrs;
using MockZStore.Modules.Inventory.Service.Features.QueryResponses;

namespace MockZStore.Modules.Inventory.Service.Features.Lookup
{
    public record LookupQuery : IQuery<InventoryLookupResponseDto>
    {
        public required string LookupType { get; set; }
    }

}
