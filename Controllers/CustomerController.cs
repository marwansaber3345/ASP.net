using FirstASP.Data;
using FirstASP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FirstASP.Controllers
{
    public class CustomerController : Controller
    {
        private readonly Dbcontextapp _db;

        public CustomerController(Dbcontextapp db)
        {
            _db = db;
        }


        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var customers = await _db.Customers
                .AsNoTracking()
                .ToListAsync(cancellationToken);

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
            if(_db.Customers.Where(c=> c.Email == customer.Email).Count()>1)
            {
                ModelState.AddModelError("Customer Email", "this Email is exist");
            }


            if(ModelState.IsValid)
            {

                _db.Customers.Add(customer);
                _db.SaveChanges();
                TempData["SuccessData"] = "Customer Has Been Added Successfully";
                return RedirectToAction("Index");
            }
                return View(customer);
            
        }


        public IActionResult Edit(int ? id)
        {
            if (id == null || id == 0)
                return NotFound();

            var Customer = _db.Customers.FirstOrDefault(c => c.Id == id);
            if (Customer == null)
                return NotFound();
        
            
            return View(Customer);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(ClsCustomer customer)
        {
            if (_db.Customers.Where(c => c.Email == customer.Email).Any())
            {
                ModelState.AddModelError("Customer Email", "this Email is exist");
            }


            if (ModelState.IsValid)
            {
                _db.Customers.Update(customer);
                _db.SaveChanges();
                TempData["SuccessData"] = "Customer Has Been Updated Successfully";
                return RedirectToAction("Index");
            }
            return View(customer);

        }

        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
                return NotFound();

            var Customer = _db.Customers.FirstOrDefault(c => c.Id == id);
            if (Customer == null)
                return NotFound();


            return View(Customer);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(ClsCustomer customer)
        {
            if (customer == null)
                return NotFound();

                _db.Customers.Remove(customer);
                _db.SaveChanges();
                TempData["SuccessData"] = "Customer Has Been Delted Successfully";
                return RedirectToAction("Index");

        }

    }
}
