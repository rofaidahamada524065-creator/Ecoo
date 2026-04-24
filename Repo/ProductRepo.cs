using EccomerceSystem.Data;
using EccomerceSystem.Models;
using EccomerceSystem.Repo.IRepo;

namespace EccomerceSystem.Repo
{
    public class ProductRepo : IProductRepo
    {
        readonly AppDbcontext context;
        public ProductRepo(AppDbcontext context)
        {
            this.context = context;
        }
        public void Add(Product product)
        {

            context.Add(product);
            context.SaveChanges();
        }

        public void Delete(int id)
        {
            var t=context.products.Find(id);
            context.products.Remove(t);
            context.SaveChanges();
        }

        public Product GetById(int id)
        {
           var t= context.products.Find(id);
            return t;
        }

        public List<Product> GetProducts()
        {
            return context.products.ToList();
        }

        public void Update(Product product)
        {
            context.products.Update(product);
            context.SaveChanges();
        }
    }
}
