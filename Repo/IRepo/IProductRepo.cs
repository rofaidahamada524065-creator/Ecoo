using EccomerceSystem.Models;

namespace EccomerceSystem.Repo.IRepo
{
    public interface IProductRepo
    {
        List<Product> GetProducts();
        void Add (Product product);
        Product GetById (int id);
        void Update (Product product);
        void Delete(int id);
    }
}
