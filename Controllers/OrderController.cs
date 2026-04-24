using EccomerceSystem.Models;
using EccomerceSystem.Repo.IRepo;
using EccomerceSystem.View_Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EccomerceSystem.Controllers
{
    public class OrderController : Controller
    {
        readonly IOrderRepo _repo;
        readonly ICustomerRepo _customerRepo;
        readonly IProductRepo _productRepo;
        public OrderController(IOrderRepo repo, ICustomerRepo _customerRepo, IProductRepo _productRepo)
        { 
            _repo = repo;
            this._customerRepo = _customerRepo;
            this._productRepo = _productRepo;
        
        }
        // GET: OrderController
        public ActionResult Index()
        {
            var data=_repo.GetAll();
            return View(data);
        }

        // GET: OrderController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: OrderController/Create
        public ActionResult Create()
        {
            OrderViewModel vm = new OrderViewModel
            {
                customers = _customerRepo.GetAll(),
                products = _productRepo.GetProducts()
            };

            return View(vm);
        }

        // POST: OrderController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(OrderViewModel order)
        {
            Order orderEntity = new Order
            {
                CustomerId = order.CustomerId,
                OrderDate = DateTime.Now,
                TotalAmount = order.TotalAmount,
             



            };

            _repo.Add(orderEntity);

            return RedirectToAction("Index");
        }

        // GET: OrderController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: OrderController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: OrderController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: OrderController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
