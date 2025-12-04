using Microsoft.EntityFrameworkCore;
using AfisolSales.Models;

namespace AfisolSales.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> tblProducts { get; set; }
        public DbSet<Sales> tblSales { get; set; }
        public DbSet<SalesLine> tblSalesLines { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Sales → SalesLines relation
            modelBuilder.Entity<Sales>()
                .HasMany(s => s.SalesLines)
                .WithOne(l => l.Sales!)
                .HasForeignKey(l => l.SalesID)
                .OnDelete(DeleteBehavior.Cascade);

            base.OnModelCreating(modelBuilder);
        }

    }
}
