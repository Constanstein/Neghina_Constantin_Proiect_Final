namespace LaptopStore.Web.Models
{
    public class Brand
    {
        public int BrandId { get; set; }
        public string Name { get; set; }
        public ICollection<Laptop>? Laptops { get; set; }
    }
}