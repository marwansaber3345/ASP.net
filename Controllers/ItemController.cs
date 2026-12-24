using FirstASP.Data;
using FirstASP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FirstASP.Controllers
{
    public class ItemController : Controller
    {
        private readonly Dbcontextapp _db;

        public ItemController(Dbcontextapp db)
        {
            _db = db;
        }

        private void LoadCategories(int? selectedId = null)
        {
            var categories = _db.Categories.ToList();
            ViewBag.CategoryList = new SelectList(categories, "id", "Name", selectedId);
        }


        public async Task<IActionResult> Index(string? search, CancellationToken CT)
        {
            if (string.IsNullOrWhiteSpace(search))
            {
                var items = await _db.items
                    .AsNoTrackingWithIdentityResolution()
                    .Include(i => i.Category)
                    .ToListAsync(CT);
                return View(items);
            }

            var filtered = await _db.items
                .AsNoTrackingWithIdentityResolution()
                .Where(i => i.Name.Contains(search))
                .ToListAsync(CT);
            return View(filtered);
        }



        public IActionResult Create()
        {
            LoadCategories();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(item item)
        {
            if (_db.items.Any(i => i.Name == item.Name))
            {
                ModelState.AddModelError("Name", "This item already exists");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _db.items.Add(item);
                    _db.SaveChanges();
                    TempData["SuccessData"] = "Item Has Been Added Successfully";
                    return RedirectToAction("Index");
                }
                catch (Exception)
                {
                    ModelState.AddModelError("", "Can't Add item now try again later");
                    LoadCategories(item.Categoryid);
                    return View(item);
                }
            }

            LoadCategories(item.Categoryid);
            return View(item);
        }

        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0)
                return NotFound();

            var item = _db.items.FirstOrDefault(i => i.Id == id);
            if (item == null)
                return NotFound();

            LoadCategories(item.Categoryid);
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(item item)
        {
            if (_db.items.Any(i => i.Name == item.Name && i.Id != item.Id))
            {
                ModelState.AddModelError("Name", "This item already exists");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _db.items.Update(item);
                    _db.SaveChanges();
                    TempData["SuccessData"] = "Item Has Been Updated Successfully";
                    return RedirectToAction("Index");
                }
                catch (Exception)
                {
                    ModelState.AddModelError("", "Can't Edit item now try again later");
                    LoadCategories(item.Categoryid);
                    return View(item);
                }
            }

            LoadCategories(item.Categoryid);
            return View(item);
        }

        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
                return NotFound();

            var item = _db.items.FirstOrDefault(i => i.Id == id);

            if (item == null)
                return NotFound();
            LoadCategories(item.Categoryid);

            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(item item)
        {
            if (item == null)
            {
                return NotFound();
            }

            try
            {
                _db.items.Remove(item);
                _db.SaveChanges();
                TempData["SuccessData"] = "Item Has Been Deleted Successfully";
                return RedirectToAction("Index");
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Can't Delete item now try again later");
                LoadCategories(item.Categoryid);
                return View(item);
            }
        }
    }
}
