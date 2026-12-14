using FirstASP.Data;
using FirstASP.Models;
using Microsoft.AspNetCore.Mvc;

namespace FirstASP.Controllers
{
    public class CustomerController : Controller
    {
        private readonly Dbcontextapp _db;

        public CustomerController(Dbcontextapp db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            IEnumerable<ClsCustomer> customers = _db.Customers.ToList();   
            return View(customers);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ClsCustomer customer)
        {
            if(ModelState.IsValid)
            {_db.Customers.Add(customer);
            _db.SaveChanges();
                return RedirectToAction("Index");
            }
                return View(customer);
            
        }
    }
}
