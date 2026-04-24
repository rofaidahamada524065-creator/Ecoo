using EccomerceSystem.Models;

namespace EccomerceSystem.View_Model
{
    public class OrderDetailsViewModel
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }

        public int TotalAmount { get; set; }
        public string CustomerName { get; set; }
        public List<OrderItem> orderItems { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

    }
}
