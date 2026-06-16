using MockZStore.BuildingBlocks.Abstractions.Cqrs;
using MockZStore.BuildingBlocks.Abstractions.Models;
using MockZStore.Modules.Inventory.Service.Models;

namespace MockZStore.Modules.Inventory.Service.Features.GetTags
{
    public record GetTagsQuery : IQuery<PaginatedEntities<TagDto>>
    {
        public string? SearchKey { get; set; }

        public int Size { get; set; }

        public int Index { get; set; }
    }
}
