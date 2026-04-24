using EccomerceSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace EccomerceSystem.Data
{
    public class AppDbcontext:DbContext
    {
        public AppDbcontext(DbContextOptions options) : base(options)
        {
        }

      

        public DbSet<Product> products {  get; set; }
        public DbSet<Order> orders { get; set; }
        public DbSet<Customer> customers { get; set; }
        public DbSet<OrderItem> items { get; set; }

        
    }
}
