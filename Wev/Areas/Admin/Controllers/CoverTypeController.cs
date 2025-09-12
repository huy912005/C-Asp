using Microsoft.AspNetCore.Mvc;
using Web.DataAccess.Repository.IRepository;
using Web.Models;
using Wev.Data;

namespace Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CoverTypeController : Controller
    {
        public readonly IUnitOfWork _unitOfWork;
        public CoverTypeController(IUnitOfWork unitOfWork) { 
            _unitOfWork = unitOfWork;
        }
        public IActionResult Index()
        {
            IEnumerable<CoverType> CategoryList = _unitOfWork.CoverType.GetAll();
            return View(CategoryList);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CoverType coverType)
        {
            if (ModelState.IsValid)
            {
                _unitOfWork.CoverType.Add(coverType);
                _unitOfWork.save();
                TempData["success"] = "Tạo mới thành công!";
                return RedirectToAction("Index");
            }
            return View(coverType);
        }
        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            //var category=_db.Categories.Find(id);
            var coverType = _unitOfWork.CoverType.GetOrDefault(u => u.Id==id);
            if (coverType == null)
            {
                return NotFound();
            }
            return View(coverType);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(CoverType coverType)
        {
            if (ModelState.IsValid)
            {
                _unitOfWork.CoverType.update(coverType);
                _unitOfWork.save();
                TempData["success"] = "Cập nhật thành công!";
                return RedirectToAction("Index");
            }
            return View(coverType);
        }
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            var category = _unitOfWork.CoverType.GetOrDefault(u => u.Id == id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(CoverType coverType)
        {
                _unitOfWork.CoverType.Remove(coverType);
                _unitOfWork.save();
                TempData["success"] = "Xóa thành công!";
                return RedirectToAction("Index");
        }
    }
}
