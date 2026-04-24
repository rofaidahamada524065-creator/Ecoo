using System.ComponentModel.DataAnnotations;

namespace EccomerceSystem.Models
{
    public class Customer
    {
        [Key]
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string Email {  get; set; }
        public List<Order>? Orders { get; set; }

    }
}
