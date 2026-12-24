using FirstASP.Models;
using Microsoft.EntityFrameworkCore;

namespace FirstASP.Data
{
    public class Dbcontextapp : DbContext
    {
        public Dbcontextapp(DbContextOptions<Dbcontextapp> options) : base(options)
        {
        }
        public DbSet<item> items { get; set; }

        public DbSet<ClsCustomer> Customers { get; set; }
        public DbSet<ClsCategory> Categories { get; set; }


    }
}
