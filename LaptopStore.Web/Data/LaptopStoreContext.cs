using Microsoft.EntityFrameworkCore;
using LaptopStore.Web.Models;

namespace LaptopStore.Web.Data
{
    public class LaptopStoreContext : DbContext
    {
        public LaptopStoreContext(DbContextOptions<LaptopStoreContext> options)
            : base(options)
        {
        }

        public DbSet<Brand> Brands { get; set; }
        public DbSet<Processor> Processors { get; set; }
        public DbSet<Laptop> Laptops { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Brand>().ToTable("Brand");
            modelBuilder.Entity<Processor>().ToTable("Processor");
            modelBuilder.Entity<Laptop>().ToTable("Laptop");
            modelBuilder.Entity<Order>().ToTable("Order");
            modelBuilder.Entity<OrderItem>().ToTable("OrderItem");
        }
    }
}