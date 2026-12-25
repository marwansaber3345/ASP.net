using FirstASP.Models;
using FirstASP.Repositories.Base;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FirstASP.Controllers
{
    public class ItemController : Controller
    {
        private readonly IRepositories<item> _itemRepo;
        private readonly IRepositories<ClsCategory> _categoryRepo;

        public ItemController(
            IRepositories<item> itemRepo,
            IRepositories<ClsCategory> categoryRepo,
            ILogger<ItemController> logger)
        {
            _itemRepo = itemRepo;
            _categoryRepo = categoryRepo;
        }

        private async Task LoadCategoriesAsync(int? selectedId = null, CancellationToken ct = default)
        {
            var categories = await _categoryRepo.FindAllAsync(ct);
            ViewBag.CategoryList = new SelectList(categories, "id", "Name", selectedId);
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var items = await _itemRepo.FindAllAsync(ct, i => i.Category!);
            return View(items);
        }

        public async Task<IActionResult> Create(CancellationToken ct)
        {
            await LoadCategoriesAsync(ct: ct);
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(item item, CancellationToken ct)
        {
            if (await _itemRepo.SelectOneAsync(i => i.Name == item.Name, ct) != null)
            {
                ModelState.AddModelError("Name", "This item already exists");
            }
            if(item.Categoryid.HasValue && await _categoryRepo.FindByidAsync(item.Categoryid.Value, ct) == null)
            {
                ModelState.AddModelError(nameof(item.Categoryid), "This category does not exist");
            }


            if (ModelState.IsValid)
            {
                if (await _itemRepo.AddAsync(item, ct))
                {
                    TempData["SuccessData"] = "Item Has Been Added Successfully";
                    return RedirectToAction("Index");
                }

                ModelState.AddModelError("", "Database error: couldn't add the item. Check your inputs or duplicates.");
            }

            await LoadCategoriesAsync(item.Categoryid, ct);
            return View(item);
        }

        public async Task<IActionResult> Edit(int? id, CancellationToken ct)
        {
            if (id == null || id == 0)
                return NotFound();

            var item = await _itemRepo.FindByidAsync(id.Value, ct);
            if (item == null)
                return NotFound();

            await LoadCategoriesAsync(item.Categoryid, ct);
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(item item, CancellationToken ct)
        {
            if (await _itemRepo.SelectOneAsync(i => i.Name == item.Name && i.Id != item.Id, ct) != null)
            {
                ModelState.AddModelError("Name", "This item already exists");
            }
            if (item.Categoryid.HasValue && await _categoryRepo.FindByidAsync(item.Categoryid.Value, ct) == null)
            {
                ModelState.AddModelError(nameof(item.Categoryid), "This category does not exist");
            }

            if (ModelState.IsValid)
            {
                var existingItem = await _itemRepo.FindByidAsync(item.Id, ct);
                if (existingItem == null)
                    return NotFound();

                existingItem.Name = item.Name;
                existingItem.Price = item.Price;
                existingItem.Categoryid = item.Categoryid;

                if (await _itemRepo.UpdateAsync(existingItem, ct))
                {
                    TempData["SuccessData"] = "Item Has Been Updated Successfully";
                    return RedirectToAction("Index");
                }

                ModelState.AddModelError("", "Database error: couldn't update the item. Check your inputs or duplicates.");
            }

            await LoadCategoriesAsync(item.Categoryid, ct);
            return View(item);
        }

        public async Task<IActionResult> Delete(int? id, CancellationToken ct)
        {
            if (id == null || id == 0)
                return NotFound();

            var item = await _itemRepo.FindByidAsync(id.Value, ct);
            if (item == null)
                return NotFound();

            await LoadCategoriesAsync(item.Categoryid, ct);
            return View(item);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var item = await _itemRepo.FindByidAsync(id, ct);
            if (item == null)
                return NotFound();

            if (await _itemRepo.DeleteAsync(item, ct))
            {
                TempData["SuccessData"] = "Item Has Been Deleted Successfully";
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("", "Database error: couldn't delete the item.");
            await LoadCategoriesAsync(item.Categoryid, ct);
            return View(item);
        }
    }
}