using MockZStore.BuildingBlocks.Abstractions.Repositories;
using MockZStore.Modules.Inventory.Service.Entities;

namespace MockZStore.Modules.Inventory.Service.Repositories;

public interface ITagRepository : IBaseRepository<Tag>
{
    Task<int> AddTagsAsync(IEnumerable<string> tagNames, CancellationToken cancellationToken = default);

    Task<(IEnumerable<Tag> items, int count)> GetTagsAsync(string searchKey, int size = 10, int index = 0);
}
