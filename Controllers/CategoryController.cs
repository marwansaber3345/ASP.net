using FirstASP.Migrations;
using FirstASP.Models;
using FirstASP.Repositories.Base;
using Microsoft.AspNetCore.Mvc;

namespace FirstASP.Controllers
{
    public class CategoryController : Controller
    {
        readonly IRepositories<ClsCategory> _repo;
        public CategoryController(IRepositories<ClsCategory> repo)
        {
            _repo = repo;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _repo.FindAllAsync("items"));
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ClsCategory category)
        {
            if (_repo.SelectOne(c => c.Name == category.Name) != null)
                ModelState.AddModelError("Name", "This Name already exists");


            if (ModelState.IsValid)
            {
                if (_repo.Add(category))
                {
                    TempData["SuccessData"] = "Category Has Been Added Successfully";
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError("", "Can't Update now Try again later");
            }

            return View(category);

        }


        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0)
                return NotFound();
            var category = _repo.SelectOne(i => i.id == id);
            if (category == null)
                return NotFound();

            return View(category);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(ClsCategory category)
        {
            if (_repo.SelectOne(i => i.Name == category.Name && i.id != category.id) != null)
                ModelState.AddModelError("Name", "This Name already exists");

            if (ModelState.IsValid)
            {
                if (_repo.Update(category))
                {
                    TempData["SuccessData"] = "Category Has Been Updated Successfully";
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError("", "Can't Update now Try again later");
            }
            return View(category);
        }

        public IActionResult Delete(int? id)
        {
            if (id == 0 || id == null)
                return NotFound();

            var category = _repo.SelectOne(c => c.id == id);
            if (category == null)
                return NotFound();

            return View(category);

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(ClsCategory category)
        {
            if (category == null)
                return NotFound();


            if (_repo.Delete(category))
            {
                TempData["SuccessData"] = "Category Has Been Deleted Successfully";
                return RedirectToAction("Index");
            }
            ModelState.AddModelError("", "Can't Delete now Try again later");

            return View(category);

        }




    }
}
