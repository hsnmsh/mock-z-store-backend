using MockZStore.BuildingBlocks.Abstractions.Repositories;

namespace MockZStore.Modules.Inventory.Service.Repositories
{
    public interface IProductRepository : IBaseRepository<Entities.Product>
    {
        Task<(IEnumerable<Entities.Product> items, int count)> GetProductsAsync(string searchKey, int size, int index);

        Task<Entities.Product?> GetProductByIdAsync(string Id);
    }
}
