using EccomerceSystem.Data;
using EccomerceSystem.Models;
using EccomerceSystem.Repo.IRepo;

namespace EccomerceSystem.Repo
{
    public class CustomerRepo : ICustomerRepo
    {
        readonly AppDbcontext context;
        public CustomerRepo(AppDbcontext context) 
        { 
            this.context = context;
        }
       

        List<Customer> ICustomerRepo.GetAll()
        {
            return context.customers.ToList();
        }
    }
}
