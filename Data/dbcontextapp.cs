using FirstASP.Models;
using Microsoft.EntityFrameworkCore;

namespace FirstASP.Data
{
    public class Dbcontextapp : DbContext
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<ClsCategory>().HasIndex(c => c.Name).IsUnique();
            modelBuilder.Entity<item>()
                .Property(i => i.Name)
                .HasMaxLength(100);
            modelBuilder.Entity<item>().HasIndex(i => i.Name).IsUnique();
            modelBuilder.Entity<ClsCustomer>()
                .Property(i => i.Email)
                .HasMaxLength(256);
            modelBuilder.Entity<ClsCustomer>().HasIndex(i => i.Email).IsUnique();


        }
        public Dbcontextapp(DbContextOptions<Dbcontextapp> options) : base(options)
        {
        }
        public DbSet<item> items { get; set; }

        public DbSet<ClsCustomer> Customers { get; set; }
        public DbSet<ClsCategory> Categories { get; set; }


    }
}
