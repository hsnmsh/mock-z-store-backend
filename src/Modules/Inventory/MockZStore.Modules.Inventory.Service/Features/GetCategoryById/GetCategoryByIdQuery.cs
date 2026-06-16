using MockZStore.BuildingBlocks.Abstractions.Cqrs;
using MockZStore.Modules.Inventory.Service.Models;

namespace MockZStore.Modules.Inventory.Service.Features.GetCategoryById
{
    public record GetCategoryByIdQuery:IQuery<CategoryDto>
    {
        public required string CategoryId { get; set; }
    }
}
