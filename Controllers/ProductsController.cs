using Freshcery.Data;
using Freshcery.Models;
using Freshcery.ViewModel;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static System.Net.Mime.MediaTypeNames;

namespace Freshcery.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;
        public ProductsController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("UserId") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            if (HttpContext.Session.GetString("adminname") == null)
            {
                return RedirectToAction("Login", "Admins");
            }
            else
            {
                var products = _context.Products.Include(p => p.Category).ToList();
                return View(products);
            }
        }

        [HttpGet]
        public IActionResult Status(int id)
        {
            if (HttpContext.Session.GetString("UserId") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var item = _context.Products.Find(id);
            if (item == null)
            {
                TempData["Message"] = "Product not Found!";
                return RedirectToAction("Index", "Products");
            }
            else
            {
                item.Status = item.Status == 1 ? 0 : 1;
                _context.Update(item);
                _context.SaveChanges();
                TempData["Message"] = "Product Update Successfully!";
                return RedirectToAction("Index", "Products");
            }
        }

        [HttpGet]
        public IActionResult Update(int id)
        {
            if (HttpContext.Session.GetString("UserId") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var item = _context.Products.Find(id);
            if (item == null)
            {
                TempData["Message"] = "Product Not Found!";
                return RedirectToAction("Index", "Products");
            }
            else
            {
                var category = _context.Categories.ToList();
                if (category != null)
                {
                    ProductViewModel viewmodel = new ProductViewModel
                    {
                        product = item,
                        categories = category
                    };
                    return View(viewmodel);
                }
                else
                {
                    return RedirectToAction("Index", "Products");
                }
            }
        }

        [HttpPost]
        public IActionResult Update(ProductViewModel model, IFormFile? image)
        {
            if (HttpContext.Session.GetString("UserId") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var product = _context.Products.Find(model.product.Id);
            if (product == null)
            {
                TempData["Message"] = "Product Not Found";
                return RedirectToAction("Index", "Products");
            }

            if (ModelState.IsValid)
            {
                // Update product properties
                product.Title = model.product.Title;
                product.Price = model.product.Price;
                product.Discount = model.product.Discount;
                product.Quantity = model.product.Quantity;
                product.Description = model.product.Description;
                product.CategoryId = model.product.CategoryId;
                product.ExpDate = model.product.ExpDate;
                product.UpdateAt = DateTime.Now;
                product.UpdateBy = HttpContext.Session.GetString("adminname").ToString();

                // Handle image upload only if a new image is provided
                if (image != null && image.Length > 0)
                {
                    var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "lib", "product");

                    // Delete old image if it exists
                    if (!string.IsNullOrEmpty(product.Image))
                    {
                        var oldImagePath = Path.Combine(_webHostEnvironment.WebRootPath, "lib", "product", product.Image);
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    // Generate unique filename and save new image
                    var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(image.FileName);
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        image.CopyTo(fileStream);
                    }

                    // Update product image path (relative to wwwroot)
                    product.Image = uniqueFileName;
                }

                _context.Products.Update(product);
                _context.SaveChanges();
                TempData["Message"] = "Product Updated Successfully!";
                return RedirectToAction("Index", "Products");
            }
            else
            {
                TempData["Message"] = "All fields are required!";
                var category = _context.Categories.ToList();
                model.categories = category;
                return View(model);
            }
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            if (HttpContext.Session.GetString("UserId") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var products = _context.Products.Include(c => c.Category).First(c => c.Id == id);
            if (products == null)
            {
                TempData["Message"] = "Product Not Found!";
                return RedirectToAction("Index", "Products");
            }
            else
            {
                return View(products);
            }
        }

        public IActionResult Create()
        {
            if (HttpContext.Session.GetString("UserId") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            if (HttpContext.Session.GetString("adminname") == null)
            {
                return RedirectToAction("Index", "Admins");
            }
            else
            {
                var categories = _context.Categories.ToList();
                if (categories.Count > 0)
                {
                    CPViewModel model = new CPViewModel
                    {
                        categories = categories
                    };
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Index", "Products");
                }

            }

        }

        [HttpPost]
        public async Task<IActionResult> Create(CPViewModel viewModel, IFormFile image)
        {
            if (HttpContext.Session.GetString("UserId") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            viewModel.product.CreatedAt = DateTime.Now;

            if (ModelState.IsValid)
            {
                // Handle image upload
                if (image != null && image.Length > 0)
                {
                    // Create directory if it doesn't exist
                    var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "lib", "product");

                    // Generate unique filename
                    var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(image.FileName);
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    // Save the file

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await image.CopyToAsync(fileStream);
                    }

                    // Save the image path to the product
                    viewModel.product.Image = uniqueFileName;
                }

                _context.Products.Add(viewModel.product);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Product Created Successfully!";
                return RedirectToAction("Index", "Products");
            }
            else
            {
                TempData["Message"] = "All Fields Are Required!";
                var category = _context.Categories.ToList();
                viewModel.categories = category;
                return View(viewModel);
            }
        }
    }
}