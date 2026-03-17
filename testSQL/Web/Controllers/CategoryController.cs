using Microsoft.AspNetCore.Mvc;
using Web.Data;
using Web.Models;

namespace Web.Controllers
{
    public class CategoryController : Controller
    {
        public readonly ApplicationDbContext _db;
        public CategoryController(ApplicationDbContext db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            IEnumerable<Category> categories = _db.Categories.ToList();
            return View(categories);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Category ctg)
        {
            if (ctg.Name == ctg.displayOrder.ToString())
            {
                ModelState.AddModelError("customError", "Không được nhập trùng");
            }
            if (ModelState.IsValid)
            {
                _db.Categories.Add(ctg);
                _db.SaveChanges();
                TempData["success"] = "Tạo mới thành công!";
                return RedirectToAction("index");
            }
            return View(ctg);
        }

        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0)
                return NotFound();
            var catergoryFind = _db.Categories.Find(id);
            if (catergoryFind == null)
                return NotFound();
            return View(catergoryFind);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Category ctg)
        {
            if (ctg.Name == ctg.displayOrder.ToString())
            {
                ModelState.AddModelError("customError", "Không được nhập trùng");
            }
            if (ModelState.IsValid)
            {
                _db.Categories.Update(ctg);
                _db.SaveChanges();
                TempData["success"] = "Chỉnh sửa thành công!";
                return RedirectToAction("index");
            }
            return View(ctg);
        }

        //delete
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
                return NotFound();
            var catergoryFind = _db.Categories.Find(id);
            if (catergoryFind == null)
                return NotFound();
            return View(catergoryFind);
        }
        [HttpPost,ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(Category ctg)
        {
            _db.Categories.Remove(ctg);
            _db.SaveChanges();
            TempData["success"] = "Xóa thành công!";
            return RedirectToAction("index");
        }
    }
}
