namespace LaptopStore.Web.Models
{
    public class Processor
    {
        public int ProcessorId { get; set; }
        public string Name { get; set; } 
        public ICollection<Laptop>? Laptops { get; set; }
    }
}