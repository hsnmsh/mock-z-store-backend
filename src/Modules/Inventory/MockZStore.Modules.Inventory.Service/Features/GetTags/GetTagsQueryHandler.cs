using MockZStore.BuildingBlocks.Abstractions.Cqrs;
using MockZStore.BuildingBlocks.Abstractions.Models;
using MockZStore.Modules.Inventory.Service.Models;
using MockZStore.Modules.Inventory.Service.Repositories;

namespace MockZStore.Modules.Inventory.Service.Features.GetTags
{
    internal class GetTagsQueryHandler : IQueryHandler<GetTagsQuery, PaginatedEntities<TagDto>>
    {
        private readonly ITagRepository _tagRepository;

        public GetTagsQueryHandler(ITagRepository tagRepository)
        {
            _tagRepository = tagRepository;
        }

        public async Task<PaginatedEntities<TagDto>> HandleAsync
        (
            GetTagsQuery query,
            CancellationToken cancellationToken = default
        )
        {
            var resultSet = await _tagRepository.GetTagsAsync(query.SearchKey ?? string.Empty, query.Size, query.Index);

            return new PaginatedEntities<TagDto>(resultSet.items.Select(t => new TagDto(t.Id, t.Name)
           ), query.Index, query.Size, resultSet.count);
        }
    }
}
