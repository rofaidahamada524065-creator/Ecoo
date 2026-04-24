using EccomerceSystem.Models;

namespace EccomerceSystem.View_Model
{
    public class OrderViewModel
    {
        public List<Customer> customers {  get; set; }
        public int CustomerId {  get; set; }
        public List<Product> products { get; set; }
        public int ProductId { get; set; }

        public int StockQuantity {  get; set; }
        public DateTime OrderDate { get; set; }
       
        public int TotalAmount { get; set; }


    }
}
