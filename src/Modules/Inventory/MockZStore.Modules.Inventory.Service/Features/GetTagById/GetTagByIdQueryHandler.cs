using MockZStore.BuildingBlocks.Abstractions.Cqrs;
using MockZStore.BuildingBlocks.Abstractions.Exceptions;
using MockZStore.Modules.Inventory.Service.Models;
using MockZStore.Modules.Inventory.Service.Repositories;

namespace MockZStore.Modules.Inventory.Service.Features.GetTagById;

internal class GetTagByIdQueryHandler : IQueryHandler<GetTagByIdQuery, TagDto>
{
    private readonly ITagRepository _tagRepository;

    public GetTagByIdQueryHandler(ITagRepository tagRepository)
    {
        _tagRepository = tagRepository;
    }

    public async Task<TagDto> HandleAsync(GetTagByIdQuery query, CancellationToken cancellationToken = default)
    {
        var tag = await _tagRepository.GetByIdAsync(query.TagId);

        if (tag is null)
        {
            throw new NotFoundException($"Tag with ID '{query.TagId}' not found.");
        }

        return new TagDto(tag.Id, tag.Name);
    }
}
