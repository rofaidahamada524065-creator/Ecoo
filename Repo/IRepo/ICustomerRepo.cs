using EccomerceSystem.Models;

namespace EccomerceSystem.Repo.IRepo
{
    public interface ICustomerRepo
    {
        List<Customer> GetAll();
    }
}
