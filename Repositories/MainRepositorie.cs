using FirstASP.Data;
using FirstASP.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace FirstASP.Repositories
{
    public class MainRepositorie<T> : IRepositories<T> where T : class
    {
        private readonly ILogger<MainRepositorie<T>> _logger;
        protected readonly Dbcontextapp _db;

        public MainRepositorie(Dbcontextapp context, ILogger<MainRepositorie<T>> logger)
        {
            _db = context;
            _logger = logger;
        }

        public async Task<bool> AddAsync(T item, CancellationToken ct = default)
        {
            try
            {
                await _db.Set<T>().AddAsync(item, ct);
                await _db.SaveChangesAsync(ct);
                return true;
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database error while adding {Entity}", typeof(T).Name);
                return false;
            }
        }

        public async Task<bool> UpdateAsync(T item, CancellationToken ct = default)
        {
            try
            {
                _db.Set<T>().Update(item);
                await _db.SaveChangesAsync(ct);
                return true;
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database error while updating {Entity}", typeof(T).Name);
                return false;
            }
        }

        public async Task<bool> DeleteAsync(T item, CancellationToken ct = default)
        {
            try
            {
                _db.Set<T>().Remove(item);
                await _db.SaveChangesAsync(ct);
                return true;
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database error while deleting {Entity}", typeof(T).Name);
                return false;
            }
        }

        public IEnumerable<T> FindAll()
        {
            return _db.Set<T>().AsNoTracking().ToList();
        }

        public IEnumerable<T> FindAll(params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = _db.Set<T>().AsNoTracking();
            foreach (var include in includes)
            {
                query = query.Include(include);
            }
            return query.ToList();
        }

        public async Task<IEnumerable<T>> FindAllAsync(CancellationToken ct = default)
        {
            return await _db.Set<T>().AsNoTracking().ToListAsync(ct);
        }

        public async Task<IEnumerable<T>> FindAllAsync(CancellationToken ct = default, params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = _db.Set<T>().AsNoTracking();
            foreach (var include in includes)
            {
                query = query.Include(include);
            }
            return await query.ToListAsync(ct);
        }

        public T? FindByid(int id)
        {
            return _db.Set<T>().Find(id);
        }

        public async Task<T?> FindByidAsync(int id, CancellationToken ct = default)
        {
            return await _db.Set<T>().FindAsync(new object[] { id }, ct);
        }

        public T? SelectOne(Expression<Func<T, bool>> match)
        {
            return _db.Set<T>().AsNoTracking().FirstOrDefault(match);
        }

        public async Task<T?> SelectOneAsync(Expression<Func<T, bool>> match, CancellationToken ct = default)
        {
            return await _db.Set<T>().AsNoTracking().FirstOrDefaultAsync(match, ct);
        }

        public async Task<int> CountAsync(Expression<Func<T, bool>> match, CancellationToken ct = default)
        {
            return await _db.Set<T>().CountAsync(match, ct);
        }
        
    }
}