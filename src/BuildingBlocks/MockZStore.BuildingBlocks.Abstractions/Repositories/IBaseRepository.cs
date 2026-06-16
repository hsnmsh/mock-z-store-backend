using System.Linq.Expressions;

namespace MockZStore.BuildingBlocks.Abstractions.Repositories
{
    public interface IBaseRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int Id);
        Task<T?> GetByIdAsync(string Id);
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
        Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate);
        IQueryable<T> Query();
        Task AddAsync(T entity);
        void Update(T entity);
        void Delete(T entity);
        Task<bool> ExistsAsync(int Id);
        Task<bool> ExistsAsync(string Id);
        Task<int> SaveChangesAsync();
    }
}
