using Microsoft.EntityFrameworkCore;
using MVCSession2.Contexts;
using MVCSession2.Repositories.Interface;
using System.Linq.Expressions;

namespace MVCSession2.Repositories.Class
{
    public class GenericRepository<T> : IGenericRepository<T>
        where T : class
    {
        private readonly GymDbContext _dbContext;
        private readonly DbSet<T> _dbSet;

        public GenericRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
            _dbSet = _dbContext.Set<T>();
        }

        public async Task<IEnumerable<T>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbSet.AsNoTracking().ToListAsync(ct);
        }

        public async Task<T?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbSet.FindAsync([id], ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<T, bool>> predicate,CancellationToken ct = default)
        {
            return await _dbSet.AnyAsync(predicate, ct);
        }

        public async Task<T?> FirstOrDefaultAsync( Expression<Func<T, bool>> predicate,bool tracking = false, CancellationToken ct = default)
        {
            return await (tracking
                ? _dbSet.FirstOrDefaultAsync(predicate, ct)
                : _dbSet.AsNoTracking().FirstOrDefaultAsync(predicate, ct));
        }

        public async Task<int> AddAsync(T entity,CancellationToken ct = default)
        {
            await _dbSet.AddAsync(entity, ct);
            return await SaveAnyAsync(ct);
        }

        public async Task<int> UpdateAsync( CancellationToken ct = default)
        {
            return await SaveAnyAsync(ct);
        }

        public async Task<int> DeleteAsync(T entity,CancellationToken ct = default)
        {
            _dbSet.Remove(entity);
            return await SaveAnyAsync(ct);
        }

        private async Task<int> SaveAnyAsync(CancellationToken ct = default) 
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }

        }
    }
}