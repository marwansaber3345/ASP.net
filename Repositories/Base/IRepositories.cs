using System.Linq.Expressions;

namespace FirstASP.Repositories.Base
{
    public interface IRepositories<T> where T:class
    {
        public T? FindByid(int id);

        public T ?SelectOne(Expression <Func<T,bool>> match);

        public IEnumerable<T> FindAll();

        public Task<T?> FindByidAsync(int id);
        public Task<IEnumerable<T>> FindAllAsync();
        public Task<IEnumerable<T>> FindAllAsync(params string[] agers);

        public IEnumerable<T> FindAll(params string[] agers);
        public bool Add(T item);
        public bool Update(T item);

        public bool Delete(T item);

    }
}
