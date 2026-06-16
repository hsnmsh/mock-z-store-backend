using Microsoft.EntityFrameworkCore;
using MockZStore.BuildingBlocks.Infrastructure.Repositories;
using MockZStore.Modules.Inventory.Infrastructure.Contexts;
using MockZStore.Modules.Inventory.Service.Entities;
using MockZStore.Modules.Inventory.Service.Repositories;

namespace MockZStore.Modules.Inventory.Infrastructure.Repositories
{
    public class ProductRepository : BaseRepository<Product>, IProductRepository
    {
        public ProductRepository(InventoryDbContext context) : base(context)
        {
        }

        public async Task<Product?> GetProductByIdAsync(string Id)
        {
            var q = this.Query().Include(p => p.Tags).Where(t => t.Id == Id);

            return await q.FirstOrDefaultAsync();
        }

        public async Task<(IEnumerable<Product> items, int count)> GetProductsAsync(string searchKey, int size, int index)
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
}
