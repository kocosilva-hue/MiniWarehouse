using Microsoft.EntityFrameworkCore;
using MiniWarehouse.Models;

namespace MiniWarehouse.Data
{
    public class AppDbContext : DbContext
    {
       
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

       
        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

           
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = Guid.NewGuid(), Name = "Jablko", Category = "Ovoce", Price = 10.5m },
                new Product { Id = Guid.NewGuid(), Name = "Mléko", Category = "Napoje", Price = 25m }
            );
        }
    }
}
