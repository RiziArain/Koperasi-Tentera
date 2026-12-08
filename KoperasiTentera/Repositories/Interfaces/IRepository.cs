using System.Linq.Expressions;

namespace KoperasiTentera.Repositories.Interfaces
{

    public interface IRepository<TEntity> where TEntity : class
    {
        Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default);
        Task AddAsync(TEntity entity,CancellationToken cancellationToken = default);
        void Update(TEntity entity);
        Task SaveChangesAsync(CancellationToken cancellationToken = default);
        Task<IReadOnlyList<TEntity>> FindAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<bool> ExistsAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default);
        void Remove(TEntity entity);
    }
}
