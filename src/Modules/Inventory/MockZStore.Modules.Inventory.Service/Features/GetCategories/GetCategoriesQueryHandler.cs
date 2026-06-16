using MockZStore.BuildingBlocks.Abstractions.Cqrs;
using MockZStore.BuildingBlocks.Abstractions.Models;
using MockZStore.Modules.Inventory.Service.Models;
using MockZStore.Modules.Inventory.Service.Repositories;

namespace MockZStore.Modules.Inventory.Service.Features.GetCategories
{
    internal class GetCategoriesQueryHandler : IQueryHandler<GetCategoriesQuery, PaginatedEntities<CategoryDto>>
    {
        private readonly ICategoryRepository _categoryRepository;

        public GetCategoriesQueryHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }
        public async Task<PaginatedEntities<CategoryDto>> HandleAsync
        (
            GetCategoriesQuery query, 
            CancellationToken cancellationToken = default
        )
        {
          
            var resultSet = await _categoryRepository.GetCategoriesAsync(query.SearchKey ?? string.Empty, query.Size, query.Index);

            return new PaginatedEntities<CategoryDto>(resultSet.items.Select(c=> new CategoryDto(c.Id, c.Name)
           ), query.Index, query.Size, resultSet.count);
        }
    }
}
