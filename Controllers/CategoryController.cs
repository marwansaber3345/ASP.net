using FirstASP.Models;
using FirstASP.Repositories.Base;
using Microsoft.AspNetCore.Mvc;


namespace FirstASP.Controllers
{
    public class CategoryController : Controller
    {
        private readonly IRepositories<ClsCategory> _repo;
        private readonly IRepositories<item> _itemRepo;
        public CategoryController(IRepositories<ClsCategory> repo, IRepositories<item> itemRepo, ILogger<CategoryController> logger)
        {
            _repo = repo;
            _itemRepo = itemRepo;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            return View(await _repo.FindAllAsync(ct, c => c.items));
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ClsCategory category, CancellationToken ct)
        {
            if (await _repo.SelectOneAsync(c => c.Name == category.Name, ct) != null)
                ModelState.AddModelError("Name", "This Name already exists");


            if (ModelState.IsValid)
            {
                if (await _repo.AddAsync(category, ct))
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
            var category = await _repo.SelectOneAsync(i => i.id == id, ct);
            if (category == null)
                return NotFound();

            return View(category);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ClsCategory category, CancellationToken ct)
        {
            if (await _repo.SelectOneAsync(i => i.Name == category.Name && i.id != category.id, ct) != null)
                ModelState.AddModelError("Name", "This Name already exists");

            if (ModelState.IsValid)
            {
                var existingItem = await _repo.FindByidAsync(category.id, ct);
                if (existingItem == null)
                    return NotFound();

                existingItem.Name = category.Name;


                if (await _repo.UpdateAsync(existingItem, ct))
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
            if (id == 0 || id == null)
                return NotFound();

            var category = await _repo.SelectOneAsync(c => c.id == id, ct);
            if (category == null)
                return NotFound();

            return View(category);

        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var category = await _repo.SelectOneAsync(c => c.id == id, ct);
            if (category == null)
            {
                return NotFound();
            }
            var itemCount = await _itemRepo.CountAsync(i => i.Id == id, ct);
            if (itemCount > 0)
            {
                ModelState.AddModelError("", $"Can't delete this category because it has {itemCount} item(s). Move or delete them first.");
                return View(category);
            }


            if (await _repo.DeleteAsync(category, ct))
            {
                TempData["SuccessData"] = "Category Has Been Deleted Successfully";
                return RedirectToAction("Index");
            }

        
            ModelState.AddModelError("", "Database error: couldn't delete the item.");
            return View(category);

        }

    }
}
