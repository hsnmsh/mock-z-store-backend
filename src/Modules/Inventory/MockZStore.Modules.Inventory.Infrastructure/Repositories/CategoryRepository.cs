using Microsoft.EntityFrameworkCore;
using MockZStore.BuildingBlocks.Infrastructure.Repositories;
using MockZStore.Modules.Inventory.Infrastructure.Contexts;
using MockZStore.Modules.Inventory.Service.Entities;
using MockZStore.Modules.Inventory.Service.Repositories;

namespace MockZStore.Modules.Inventory.Infrastructure.Repositories;

public class CategoryRepository : BaseRepository<Category>, ICategoryRepository
{
    public CategoryRepository(InventoryDbContext context) : base(context)
    {
    }

    public async Task<int> AddCategoriesAsync
    (
        IEnumerable<string> categoryNames, 
        CancellationToken cancellationToken = default
    )
    {
        var entities = categoryNames.Select(n => new Category { Name = n }).ToList();

        await _dbSet.AddRangeAsync(entities, cancellationToken);

        return await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<(IEnumerable<Category> items, int count)> GetCategoriesAsync(string searchKey, int size = 10, int index = 0)
    {
        var q = this.Query();

        if (!string.IsNullOrWhiteSpace(searchKey))
        {
            var key = searchKey!.Trim();
            q = q.Where(c => c.Name != null && c.Name.Contains(key));
        }

        var totalCount = await q.CountAsync();

        var items = await q
            .OrderBy(c => c.Name)
            .Skip(index * size)
            .Take(size)
            .ToListAsync();

        return (items, totalCount);
    }
}
