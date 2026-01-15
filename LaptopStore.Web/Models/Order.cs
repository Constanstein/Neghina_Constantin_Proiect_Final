namespace LaptopStore.Web.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public string CustomerName { get; set; }
        public string Address { get; set; }
        public DateTime OrderDate { get; set; }
        public ICollection<OrderItem>? OrderItems { get; set; }
    }
}