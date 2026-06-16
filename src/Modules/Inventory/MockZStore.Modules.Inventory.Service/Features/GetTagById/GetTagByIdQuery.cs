using MockZStore.BuildingBlocks.Abstractions.Cqrs;
using MockZStore.Modules.Inventory.Service.Models;

namespace MockZStore.Modules.Inventory.Service.Features.GetTagById
{
    public record GetTagByIdQuery : IQuery<TagDto>
    {
        public required string TagId { get; set; }
    }
}
