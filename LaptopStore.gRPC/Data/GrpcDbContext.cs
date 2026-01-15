using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LaptopStore.gRPC.Data
{
    
    [Table("Brand")] 
    public class Brand
    {
        [Key]
        public int BrandId { get; set; }
        public string Name { get; set; }
    }


    public class GrpcDbContext : DbContext
    {
        public GrpcDbContext(DbContextOptions<GrpcDbContext> options) : base(options) { }

        public DbSet<Brand> Brands { get; set; }
    }
}