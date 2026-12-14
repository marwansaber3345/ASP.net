using FirstASP.Data;
using FirstASP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace FirstASP.Controllers
{
    public class ItemController : Controller
    {
        public ItemController(Dbcontextapp db)
                {
            _db = db;
                }
        private readonly Dbcontextapp _db;

        public IActionResult Index()
        {
            IEnumerable<item> items = _db.items.ToList();
            return View(items);
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(item item)
        {
            if(_db.items.Where(i=>i.Name == item.Name).Count() > 1)
            {
                ModelState.AddModelError("Item name", "this item is exists");
            }


          if(ModelState.IsValid)
            {  _db.items.Add(item);
             _db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(item);
        }

    }
}
