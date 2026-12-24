using FirstASP.Data;
using FirstASP.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace FirstASP.Repositories
{
    public class MainRepositorie<T> : IRepositories<T> where T : class
    {
        protected readonly Dbcontextapp _db;
        public MainRepositorie(Dbcontextapp contxt)
        {
            _db = contxt;

        }

        public bool Add(T item)
        {
            try
            {
                _db.Set<T>().Add(item);
                _db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool Delete(T item)
        {
            try
            {
                _db.Set<T>().Remove(item);
                _db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public IEnumerable<T> FindAll()
        {
            return _db.Set<T>().ToList();
        }
        public IEnumerable<T> FindAll(params string[] agers)
        {
            IQueryable<T> Query = _db.Set<T>();
            if (agers.Length > 0)
            {
                foreach (var item in agers)
                {
                    Query = Query.Include(item);
                }

            }
            return Query.ToList();
        }
        public async Task<IEnumerable<T>> FindAllAsync()
        {
            return await _db.Set<T>().AsNoTracking().ToListAsync();

        }

        public async Task<IEnumerable<T>> FindAllAsync(params string[] agers)
        {
            IQueryable<T> Query = _db.Set<T>();
            if (agers.Length > 0)
            {
                foreach (var item in agers)
                {
                    Query = Query.Include(item);
                }

            }
            return await Query.ToListAsync();
        }

        public T? FindByid(int id)
        {
            return _db.Set<T>().Find(id);
        }

        public async Task<T?> FindByidAsync(int id)
        {
            return await _db.Set<T>().FindAsync(id);
        }

        public T? SelectOne(Expression<Func<T, bool>> match)
        {
            return _db.Set<T>().AsNoTracking().FirstOrDefault(match);
        }

        public bool Update(T item)
        {
            try
            {
                _db.Set<T>().Update(item);
                _db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
