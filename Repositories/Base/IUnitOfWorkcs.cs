using FirstASP.Models;

namespace FirstASP.Repositories.Base
{
    public interface IUnitOfWorkcs : IDisposable
    {
        IRepositories<ClsCategory> category { get; }
        IRepositories<ClsCustomer> customer { get; }
        IRepositories<item> item { get; }

        int CommitChanges();
        Task<bool> CommitChangesAsync(CancellationToken ct = default);
    }
}