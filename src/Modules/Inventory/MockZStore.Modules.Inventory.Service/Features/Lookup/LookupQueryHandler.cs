using MockZStore.BuildingBlocks.Abstractions.Cqrs;
using MockZStore.BuildingBlocks.Abstractions.Models;
using MockZStore.Modules.Inventory.Service.Features.QueryResponses;
using MockZStore.Modules.Inventory.Service.Repositories;

namespace MockZStore.Modules.Inventory.Service.Features.Lookup;

public class LookupQueryHandler : IQueryHandler<LookupQuery, InventoryLookupResponseDto>
{
    private readonly ITagRepository _tagRepository;
    private readonly ICategoryRepository _categoryRepository;

    public LookupQueryHandler(ITagRepository tagRepository, ICategoryRepository categoryRepository)
    {
        _tagRepository = tagRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<InventoryLookupResponseDto> HandleAsync(LookupQuery query, CancellationToken cancellationToken = default)
    {
        switch (query.LookupType.ToLower())
        {
            case "tag":
                var tags = await _tagRepository.GetAllAsync();

                return new InventoryLookupResponseDto(tags.Select(t => new LookupDto<string>(t.Id.ToString(), t?.Name ?? string.Empty)));

            case "category":
                var categories = await _categoryRepository.GetAllAsync();

                return new InventoryLookupResponseDto(categories.Select(c => new LookupDto<string>(c.Id.ToString(), c?.Name ?? string.Empty)));

            default:
                throw new ArgumentException($"Unsupported lookup type: {query.LookupType}");
        }
    }
}
