using EccomerceSystem.Models;

namespace EccomerceSystem.Repo.IRepo
{
    public interface IOrderRepo
    {
        void Add(Order order);
        List<Order> GetAll();
    }
}
