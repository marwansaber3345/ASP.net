using FirstASP.Data;
using FirstASP.Models;
using FirstASP.Repositories.Base;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FirstASP.Controllers
{
    public class CustomerController : Controller
    {
        private readonly Dbcontextapp _db;
        private readonly IRepositories<ClsCustomer> _repo;

        public CustomerController(Dbcontextapp db, IRepositories<ClsCustomer> repo)
        {
            _repo = repo;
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
            if (_db.Customers.Any(c => c.Email == customer.Email))
            {
                ModelState.AddModelError("Email", "This email already exists");
            }


            if (ModelState.IsValid)
            {
                try
                {
                    _db.Customers.Add(customer);
                    _db.SaveChanges();
                    TempData["SuccessData"] = "Customer Has Been Added Successfully";
                    return RedirectToAction("Index");
                }
                catch (Exception)
                {

                    ModelState.AddModelError("", "Can't Save now Try again later");
                    return View(customer);
                }
            }
            return View(customer);

        }


        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0)
                return NotFound();

            var Customer = _repo.FindByid((int)id);
            if (Customer == null)
                return NotFound();


            return View(Customer);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(ClsCustomer customer)
        {
            if (_db.Customers.Any(c => c.Email == customer.Email && c.Id != customer.Id))
            {
                ModelState.AddModelError("Email", "This email already exists");
            }


            if (ModelState.IsValid)
            {

                try
                {
                    _db.Customers.Update(customer);
                    _db.SaveChanges();
                    TempData["SuccessData"] = "Customer Has Been Updated Successfully";
                    return RedirectToAction("Index");
                }
                catch (Exception)
                {

                    ModelState.AddModelError("", "Can't Update now Try again later");
                    return View(customer);
                }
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
            try
            {
                _db.Customers.Remove(customer);
                _db.SaveChanges();
                TempData["SuccessData"] = "Customer Has Been Deleted Successfully";
                return RedirectToAction("Index");
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Can't Delete now Try again later");
                return View(customer);
            }



        }

    }
}
