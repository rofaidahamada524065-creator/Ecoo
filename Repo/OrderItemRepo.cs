using EccomerceSystem.Data;
using EccomerceSystem.Models;
using EccomerceSystem.Repo.IRepo;

namespace EccomerceSystem.Repo
{
    public class OrderItemRepo : IOrderItemRepo
    {
        readonly AppDbcontext context;
        public OrderItemRepo(AppDbcontext context)
        {
            this.context = context;
        }
        public List<OrderItem> GetItems()
        {
           return context.items.ToList();
        }
    }
}
