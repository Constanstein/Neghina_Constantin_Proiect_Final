using System.ComponentModel.DataAnnotations.Schema;

namespace LaptopStore.Web.Models
{
    public class Laptop
    {
        public int LaptopId { get; set; }
        public string Model { get; set; } 
        public int Ram { get; set; } 
        public string Storage { get; set; } 
        public double Inches { get; set; } 

        [Column(TypeName = "decimal(18, 2)")]
        public decimal Price { get; set; }

        public string Gpu { get; set; }

        public int BrandId { get; set; }
        public Brand? Brand { get; set; }

        public int ProcessorId { get; set; }
        public Processor? Processor { get; set; }
    }
}