using MockZStore.BuildingBlocks.Abstractions.Models;

namespace MockZStore.Modules.Inventory.Service.Features.QueryResponses
{
    public record InventoryLookupResponseDto(IEnumerable<LookupDto<string>> Lookups);
}
