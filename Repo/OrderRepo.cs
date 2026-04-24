using EccomerceSystem.Data;
using EccomerceSystem.Models;
using EccomerceSystem.Repo.IRepo;

namespace EccomerceSystem.Repo
{
    public class OrderRepo : IOrderRepo
    {
        readonly AppDbcontext context;
        public OrderRepo(AppDbcontext context)
        {
            this.context = context;
        }
        public void Add(Order order)
        {
            context.orders.Add(order);
            context.SaveChanges();
        }

        public List<Order> GetAll()
        {
            return context.orders.ToList();
        }
    }
}
