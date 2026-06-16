using MockZStore.BuildingBlocks.Abstractions.Repositories;
using MockZStore.Modules.Inventory.Service.Entities;

namespace MockZStore.Modules.Inventory.Service.Repositories;

public interface ICategoryRepository : IBaseRepository<Category>
{
    Task<int> AddCategoriesAsync(IEnumerable<string> categoryNames, CancellationToken cancellationToken = default);

    Task<(IEnumerable<Category> items, int count)> GetCategoriesAsync(string searchKey, int size = 10, int index = 0);
}
