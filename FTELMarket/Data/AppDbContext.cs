using FTELMarket.Models;
using Microsoft.EntityFrameworkCore;

namespace FTELMarket.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderLine> OrderLines { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "PlayStation 5" },
                new Category { Id = 2, Name = "Nintendo Switch" },
                new Category { Id = 3, Name = "Xbox Series X" },
                new Category { Id = 4, Name = "PC" }
            );
        }
    }
}