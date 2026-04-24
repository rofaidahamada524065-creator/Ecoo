using System.ComponentModel.DataAnnotations;

namespace EccomerceSystem.Models
{
    public class Product
    {
        [Key]
        public int productId { get; set; }
        public string productName { get; set; }
        public decimal price { get; set; }
        public string description { get; set; }
        public int StockQuantity{ get; set; }
        public List<OrderItem>? Items { get; set; }

    }
}
