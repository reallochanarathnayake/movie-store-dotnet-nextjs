using MovieStore.Application.Abstractions.Persistence.Common;
using MovieStore.Persistence.Data;

namespace MovieStore.Persistence.Repositories.Common
{
    public class GenericRepository<T>(ApplicationDbContext dbContext) : IGenericRepository<T> where T : class
    {
        public async Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
            await dbContext.Set<T>().FindAsync([id], cancellationToken);

        public async Task<T> AddAsync(T entity, CancellationToken cancellationToken)
        {
            dbContext.Set<T>().Add(entity);
            await dbContext.SaveChangesAsync(cancellationToken);

            return entity;
        }

        public async Task UpdateAsync(T entity, CancellationToken cancellationToken)
        {
            dbContext.Set<T>().Update(entity);
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(T entity, CancellationToken cancellationToken)
        {
            dbContext.Set<T>().Remove(entity);
            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
