using FirstASP.Models;
using FirstASP.Repositories.Base;
using Microsoft.AspNetCore.Mvc;

namespace FirstASP.Controllers
{
    public class CustomerController : Controller
    {
        private readonly IRepositories<ClsCustomer> _repo;
        private readonly ILogger<CustomerController> _logger;

        public CustomerController(
            IRepositories<ClsCustomer> repo,
            ILogger<CustomerController> logger)
        {
            _repo = repo;
            _logger = logger;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var customers = await _repo.FindAllAsync();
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
            if (await _repo.SelectOneAsync(c => c.Email == customer.Email, ct) != null)
            {
                ModelState.AddModelError("Email", "This email already exists");
            }

            if (ModelState.IsValid)
            {
                if (await _repo.AddAsync(customer, ct))
                {
                    TempData["SuccessData"] = "Customer Has Been Added Successfully";
                    return RedirectToAction("Index");
                }

                _logger.LogError("Failed to add customer with email {Email}", customer.Email);
                ModelState.AddModelError("", "Database error: couldn't add the customer. Check your inputs or duplicates.");
            }

            return View(customer);
        }

        public async Task<IActionResult> Edit(int? id, CancellationToken ct)
        {
            if (id == null || id == 0)
                return NotFound();

            var customer = await _repo.FindByidAsync(id.Value, ct);
            if (customer == null)
                return NotFound();

            return View(customer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ClsCustomer customer, CancellationToken ct)
        {
            if (await _repo.SelectOneAsync(c => c.Email == customer.Email && c.Id != customer.Id, ct) != null)
            {
                ModelState.AddModelError("Email", "This email already exists");
            }

            if (ModelState.IsValid)
            {
                var existingCustomer = await _repo.FindByidAsync(customer.Id, ct);
                if (existingCustomer == null)
                    return NotFound();

                existingCustomer.Name = customer.Name;
                existingCustomer.Email = customer.Email;
                existingCustomer.age = customer.age;

                if (await _repo.UpdateAsync(existingCustomer, ct))
                {
                    TempData["SuccessData"] = "Customer Has Been Updated Successfully";
                    return RedirectToAction("Index");
                }

                _logger.LogError("Failed to update customer {CustomerId}", customer.Id);
                ModelState.AddModelError("", "Database error: couldn't update the customer. Check your inputs or duplicates.");
            }

            return View(customer);
        }

        public async Task<IActionResult> Delete(int? id, CancellationToken ct)
        {
            if (id == null || id == 0)
                return NotFound();

            var customer = await _repo.FindByidAsync(id.Value, ct);
            if (customer == null)
                return NotFound();

            return View(customer);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var customer = await _repo.FindByidAsync(id, ct);
            if (customer == null)
                return NotFound();

            if (await _repo.DeleteAsync(customer, ct))
            {
                TempData["SuccessData"] = "Customer Has Been Deleted Successfully";
                return RedirectToAction("Index");
            }

            _logger.LogError("Failed to delete customer {CustomerId}", id);
            ModelState.AddModelError("", "Database error: couldn't delete the customer. It may be linked to other records.");
            return View(customer);
        }
    }
}