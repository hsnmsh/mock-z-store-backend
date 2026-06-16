using MockZStore.BuildingBlocks.Abstractions.Cqrs;
using MockZStore.BuildingBlocks.Abstractions.Models;
using MockZStore.Modules.Inventory.Service.Models;
using MockZStore.Modules.Inventory.Service.Repositories;

namespace MockZStore.Modules.Inventory.Service.Features.GetProducts
{
    internal class GetProductsQueryHandler : IQueryHandler<GetProductsQuery, PaginatedEntities<ProductDto>>
    {
        private readonly IProductRepository _productRepository;

        public GetProductsQueryHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        public async Task<PaginatedEntities<ProductDto>> HandleAsync(GetProductsQuery query, CancellationToken cancellationToken = default)
        {
            var resultSet = await _productRepository.GetProductsAsync(query.SearchKey ?? string.Empty, query.Size, query.Index);

            return new PaginatedEntities<ProductDto>(resultSet.items.Select(t => new ProductDto
            {
                Id = t.Id,
                Name = t.Name ?? string.Empty,
                AvailableQuantity = t.AvailableQuantity

            }), query.Index, query.Size, resultSet.count);
        }
    }
}
