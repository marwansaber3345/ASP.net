using FirstASP.Data;
using FirstASP.Models;
using FirstASP.Repositories.Base;
using Microsoft.EntityFrameworkCore;

namespace FirstASP.Repositories
{
    public class UnitOfwork : IUnitOfWorkcs
    {
        private readonly Dbcontextapp _db;
        private readonly ILogger<UnitOfwork> _logger;

        public IRepositories<ClsCategory> category { get; private set; }
        public IRepositories<ClsCustomer> customer { get; private set; }
        public IRepositories<item> item { get; private set; }

        public UnitOfwork(Dbcontextapp db, ILogger<UnitOfwork> logger)
        {
            _db = db;
            _logger = logger;

            category = new MainRepositorie<ClsCategory>(_db);
            customer = new MainRepositorie<ClsCustomer>(_db);
            item = new MainRepositorie<item>(_db);
        }

        public int CommitChanges()
        {
            return _db.SaveChanges();
        }

        public async Task<bool> CommitChangesAsync(CancellationToken ct = default)
        {
            try
            {
                await _db.SaveChangesAsync(ct);
                return true;
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database error while saving changes.");
                return false;
            }
        }

        public void Dispose()
        {
            _db.Dispose();
        }
    }
}