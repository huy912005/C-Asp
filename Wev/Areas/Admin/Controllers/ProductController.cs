using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Web.DataAccess.Repository.IRepository;
using Web.Models;
using Web.ViewModels;
using Wev.Data;

namespace Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : Controller
    {
        public readonly IUnitOfWork _unitOfWork;
        public IWebHostEnvironment _webHostEnvironment;
        public ProductController(IUnitOfWork unitOfWork, IWebHostEnvironment _webHostEnvironment) { 
            _unitOfWork = unitOfWork;
            this._webHostEnvironment = _webHostEnvironment;
        }
        public IActionResult Index()
        {
            IEnumerable<Product> productList = _unitOfWork.Product.GetAll();
            return View(productList);
        }
        #region Api_GetAll
        [HttpGet]
        public IActionResult GetAll()
        {
            var productList = _unitOfWork.Product.GetAll(includeProperties: "Category,CoverType");
            return Json(new { data = productList });
        }
        # endregion
        public IActionResult UpSert(int? id)
        {
            ProductVM productVM = new ProductVM();
            productVM.Product = new Product();
            productVM.CategoryList = _unitOfWork.Category.GetAll().Select(
                    u => new SelectListItem()
                    {
                        Text = u.Name,
                        Value = u.Id.ToString()
                    }
                );
            productVM.CoverTypeList = _unitOfWork.CoverType.GetAll().Select(
                u => new SelectListItem()
                {
                    Text = u.Name,
                    Value = u.Id.ToString()
                }
            );
            if (id == null || id == 0)
            {
                //thêm mới sản phẩm
                return View(productVM);
            }
            else
            {
                //cập nhật sản phẩm
                productVM.Product = _unitOfWork.Product.GetOrDefault(u => u.id==id);
            }
            return View(productVM);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpSert(ProductVM obj , IFormFile file)
        {
            if (obj.Product.id != 0)
            {
                ModelState.Remove("file");
                ModelState.Remove("Product.ImageUrl");
            }
            if (ModelState.IsValid)
            {
                //upload image
                if (file != null)
                {
                    string wwwRootPath = _webHostEnvironment.WebRootPath;
                    string fileName = Guid.NewGuid().ToString(); // tạo tên file ngẫu nhiên
                    var uploads = Path.Combine(wwwRootPath, @"Images\products"); // thư mục lưu ảnh
                    // Nếu thư mục chưa tồn tại thì tạo mới
                    if (!Directory.Exists(uploads))
                    {
                        Directory.CreateDirectory(uploads);
                    }
                    var extension = Path.GetExtension(file.FileName); // lấy đuôi file
                    // Nếu sản phẩm đã có ảnh cũ => xóa trước
                    if (!string.IsNullOrEmpty(obj.Product.ImageUrl))
                    {
                        var oldImagePath = Path.Combine(wwwRootPath, obj.Product.ImageUrl.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }
                    // Lưu ảnh mới
                    using (var fileStreams = new FileStream(Path.Combine(uploads, fileName + extension), FileMode.Create))
                    {
                        file.CopyTo(fileStreams);
                    }
                    // Gán đường dẫn ảnh cho sản phẩm
                    obj.Product.ImageUrl = @"\Images\products\" + fileName + extension;
                }
                if (obj.Product.id != 0)
                {
                    _unitOfWork.Product.Update(obj.Product);
                    _unitOfWork.save();
                    TempData["success"] = "Cập nhật thành công!";
                }
                else
                {
                    _unitOfWork.Product.Add(obj.Product);
                    _unitOfWork.save();
                    TempData["success"] = "Thêm mới thành công!";
                }
                return RedirectToAction("Index");
            }
            return View(obj);
        }
        [HttpDelete]
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0) return NotFound();

            var product = _unitOfWork.Product.GetOrDefault(u => u.id == id);
            if (product == null) return NotFound();

            // Xóa ảnh nếu có
            if (!string.IsNullOrEmpty(product.ImageUrl))
            {
                string wwwRootPath = _webHostEnvironment.WebRootPath;
                var oldImagePath = Path.Combine(wwwRootPath, product.ImageUrl.TrimStart('\\'));

                if (System.IO.File.Exists(oldImagePath))
                {
                    try
                    {
                        System.IO.File.Delete(oldImagePath);
                    }
                    catch (IOException)
                    {
                        // Nếu file đang bị lock thì bỏ qua
                    }
                }
            }

            _unitOfWork.Product.Remove(product);
            _unitOfWork.save();

            return Json(new { success = true, message = "Xóa thành công!" });
        }
    }
}
