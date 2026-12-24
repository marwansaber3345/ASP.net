using System.Linq.Expressions;

namespace FirstASP.Repositories.Base
{
    public interface IRepositories<T> where T : class
    {
        T? FindByid(int id);
        Task<T?> FindByidAsync(int id, CancellationToken ct = default);

        T? SelectOne(Expression<Func<T, bool>> match);
        Task<T?> SelectOneAsync(Expression<Func<T, bool>> match, CancellationToken ct = default);

        IEnumerable<T> FindAll();
        IEnumerable<T> FindAll(params Expression<Func<T, object>>[] includes);

        Task<IEnumerable<T>> FindAllAsync(CancellationToken ct = default);
        Task<IEnumerable<T>> FindAllAsync(CancellationToken ct = default, params Expression<Func<T, object>>[] includes);

        Task<int> CountAsync(Expression<Func<T, bool>> match, CancellationToken ct = default);

        Task<bool> AddAsync(T item, CancellationToken ct = default);
        Task<bool> UpdateAsync(T item, CancellationToken ct = default);
        Task<bool> DeleteAsync(T item, CancellationToken ct = default);
    }
}