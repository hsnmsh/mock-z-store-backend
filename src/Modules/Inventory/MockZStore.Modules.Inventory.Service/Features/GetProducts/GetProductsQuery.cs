using MockZStore.BuildingBlocks.Abstractions.Cqrs;
using MockZStore.BuildingBlocks.Abstractions.Models;
using MockZStore.Modules.Inventory.Service.Models;

namespace MockZStore.Modules.Inventory.Service.Features.GetProducts
{
    public record GetProductsQuery : IQuery<PaginatedEntities<ProductDto>>
    {
        public string? SearchKey { get; set; }

        public int Size { get; set; }

        public int Index { get; set; }
    }
}
