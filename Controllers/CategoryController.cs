using FirstASP.Models;
using FirstASP.Repositories.Base;
using Microsoft.AspNetCore.Mvc;

namespace FirstASP.Controllers
{
    public class CategoryController : Controller
    {
        private readonly IUnitOfWorkcs _uow;

        public CategoryController(IUnitOfWorkcs uow)
        {
            _uow = uow;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            return View(await _uow.category.FindAllAsync(ct, c => c.items));
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ClsCategory category, CancellationToken ct)
        {
            if (await _uow.category.SelectOneAsync(c => c.Name == category.Name, ct) != null)
                ModelState.AddModelError("Name", "This Name already exists");

            if (ModelState.IsValid)
            {
                _uow.category.Add(category);
                if (await _uow.CommitChangesAsync(ct))
                {
                    TempData["SuccessData"] = "Category Has Been Added Successfully";
                    return RedirectToAction("Index");
                }

                ModelState.AddModelError("", "Database error: couldn't add the category.");
            }

            return View(category);
        }

        public async Task<IActionResult> Edit(int? id, CancellationToken ct)
        {
            if (id == null || id == 0)
                return NotFound();

            var category = await _uow.category.FindByidAsync(id.Value, ct);
            if (category == null)
                return NotFound();

            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ClsCategory category, CancellationToken ct)
        {
            if (await _uow.category.SelectOneAsync(i => i.Name == category.Name && i.id != category.id, ct) != null)
                ModelState.AddModelError("Name", "This Name already exists");

            if (ModelState.IsValid)
            {
                var existingItem = await _uow.category.FindByidAsync(category.id, ct);
                if (existingItem == null)
                    return NotFound();

                existingItem.Name = category.Name;

                _uow.category.Update(existingItem);
                if (await _uow.CommitChangesAsync(ct))
                {
                    TempData["SuccessData"] = "Category Has Been Updated Successfully";
                    return RedirectToAction("Index");
                }

                ModelState.AddModelError("", "Database error: couldn't update the category.");
            }

            return View(category);
        }

        public async Task<IActionResult> Delete(int? id, CancellationToken ct)
        {
            if (id == null || id == 0)
                return NotFound();

            var category = await _uow.category.FindByidAsync(id.Value, ct);
            if (category == null)
                return NotFound();

            return View(category);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var category = await _uow.category.FindByidAsync(id, ct);
            if (category == null)
                return NotFound();

            var itemCount = await _uow.item.CountAsync(i => i.Categoryid == id, ct);
            if (itemCount > 0)
            {
                ModelState.AddModelError("", $"Can't delete this category because it has {itemCount} item(s). Move or delete them first.");
                return View(category);
            }

            _uow.category.Delete(category);
            if (await _uow.CommitChangesAsync(ct))
            {
                TempData["SuccessData"] = "Category Has Been Deleted Successfully";
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("", "Database error: couldn't delete the category.");
            return View(category);
        }
    }
}