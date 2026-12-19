using FirstASP.Data;
using FirstASP.Repositories.Base;
using Microsoft.EntityFrameworkCore;

namespace FirstASP.Repositories
{
    public class MainRepositorie<T> : IRepositories<T> where T:class
    {
        protected Dbcontextapp _db;
        public MainRepositorie(Dbcontextapp contxt)
                {
               _db = contxt;
                    
                }

        public IEnumerable<T> FindAll()
        {
            return _db.Set<T>().ToList();
        }

        public async Task<IEnumerable<T>> FindAllAsync()
        {
            return await _db.Set<T>().ToListAsync();

        }

        public T FindByid(int id)
        {
            return _db.Set<T>().Find(id);
        }

        public async Task<T> FindByidAsync(int id)
        {
            return await _db.Set<T>().FindAsync(id);
        }
    }
}
