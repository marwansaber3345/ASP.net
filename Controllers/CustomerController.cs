using FirstASP.Models;
using FirstASP.Repositories.Base;
using Microsoft.AspNetCore.Mvc;

namespace FirstASP.Controllers
{
    public class CustomerController : Controller
    {
        private readonly IUnitOfWorkcs _uow;

        public CustomerController(IUnitOfWorkcs uow)
        {
            _uow = uow;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var customers = await _uow.customer.FindAllAsync(ct);
            return View(customers);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ClsCustomer customer, CancellationToken ct)
        {
            if (await _uow.customer.SelectOneAsync(c => c.Email == customer.Email, ct) != null)
            {
                ModelState.AddModelError("Email", "This email already exists");
            }

            if (ModelState.IsValid)
            {
                _uow.customer.Add(customer);
                if (await _uow.CommitChangesAsync(ct))
                {
                    TempData["SuccessData"] = "Customer Has Been Added Successfully";
                    return RedirectToAction("Index");
                }

                ModelState.AddModelError("", "Database error: couldn't add the customer. Check your inputs or duplicates.");
            }

            return View(customer);
        }

        public async Task<IActionResult> Edit(int? id, CancellationToken ct)
        {
            if (id == null || id == 0)
                return NotFound();

            var customer = await _uow.customer.FindByidAsync(id.Value, ct);
            if (customer == null)
                return NotFound();

            return View(customer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ClsCustomer customer, CancellationToken ct)
        {
            if (await _uow.customer.SelectOneAsync(c => c.Email == customer.Email && c.Id != customer.Id, ct) != null)
            {
                ModelState.AddModelError("Email", "This email already exists");
            }

            if (ModelState.IsValid)
            {
                var existingCustomer = await _uow.customer.FindByidAsync(customer.Id, ct);
                if (existingCustomer == null)
                    return NotFound();

                existingCustomer.Name = customer.Name;
                existingCustomer.Email = customer.Email;
                existingCustomer.age = customer.age;

                _uow.customer.Update(existingCustomer);
                if (await _uow.CommitChangesAsync(ct))
                {
                    TempData["SuccessData"] = "Customer Has Been Updated Successfully";
                    return RedirectToAction("Index");
                }

                ModelState.AddModelError("", "Database error: couldn't update the customer. Check your inputs or duplicates.");
            }

            return View(customer);
        }

        public async Task<IActionResult> Delete(int? id, CancellationToken ct)
        {
            if (id == null || id == 0)
                return NotFound();

            var customer = await _uow.customer.FindByidAsync(id.Value, ct);
            if (customer == null)
                return NotFound();

            return View(customer);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var customer = await _uow.customer.FindByidAsync(id, ct);
            if (customer == null)
                return NotFound();

            _uow.customer.Delete(customer);
            if (await _uow.CommitChangesAsync(ct))
            {
                TempData["SuccessData"] = "Customer Has Been Deleted Successfully";
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("", "Database error: couldn't delete the customer. It may be linked to other records.");
            return View(customer);
        }
    }
}