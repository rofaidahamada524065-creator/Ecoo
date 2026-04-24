using EccomerceSystem.Models;

namespace EccomerceSystem.Repo.IRepo
{
    public interface IOrderItemRepo
    {
        List<OrderItem> GetItems();
    }
}
