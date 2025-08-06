using B09C06_w010.Models;
using Microsoft.AspNetCore.Mvc;

namespace B09C06_w010.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly StockContext _context;
        public CategoriesController(StockContext db)
        {
            _context = db;
        }
        public IActionResult Index()
        {
            var model = _context.Categories.OrderBy(c => c.Name).ToList();
            return View(model);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Category entity)
        {
            _context.Categories.Add(entity);
           if( _context.SaveChanges()>0)
            {
                return RedirectToAction("Index");
            }
            ModelState.AddModelError("", "Save failed");
            return View(entity);
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var model = _context.Categories.Find(id);

            return View(model);
        }
        [HttpPost]
        public IActionResult Edit(Category entity)
        {
            //_context.Categories.Add(entity);
            _context.Categories.Update(entity);
            if (_context.SaveChanges() > 0)
            {
                return RedirectToAction("Index");
            }
            ModelState.AddModelError("", "Save failed");
            return View(entity);
        }
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var model = _context.Categories.Find(id);
            _context.Categories.Remove(model);
            _context.SaveChanges();
            return RedirectToAction("Index");
            
        }
    }
}
