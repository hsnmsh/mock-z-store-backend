using Microsoft.EntityFrameworkCore;
using MockZStore.BuildingBlocks.Infrastructure.Repositories;
using MockZStore.Modules.Inventory.Infrastructure.Contexts;
using MockZStore.Modules.Inventory.Service.Entities;
using MockZStore.Modules.Inventory.Service.Repositories;

namespace MockZStore.Modules.Inventory.Infrastructure.Repositories;

public class TagRepository : BaseRepository<Tag>, ITagRepository
{
    public TagRepository(InventoryDbContext context) : base(context)
    {
    }

    public async Task<int> AddTagsAsync
    (
        IEnumerable<string> tagNames,
        CancellationToken cancellationToken = default
    )
    {
        var entities = tagNames.Select(n => new Tag { Name = n }).ToList();

        await _dbSet.AddRangeAsync(entities, cancellationToken);

        return await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<(IEnumerable<Tag> items, int count)> GetTagsAsync(string searchKey, int size = 10, int index = 0)
    {
        var q = this.Query();

        if (!string.IsNullOrWhiteSpace(searchKey))
        {
            var key = searchKey!.Trim();
            q = q.Where(t => t.Name != null && t.Name.Contains(key));
        }

        var totalCount = await q.CountAsync();

        var items = await q
            .OrderBy(t => t.Name)
            .Skip(index * size)
            .Take(size)
            .ToListAsync();

        return (items, totalCount);
    }
}
