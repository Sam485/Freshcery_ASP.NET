using Freshcery.Data;
using Freshcery.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.ValueGeneration.Internal;

namespace Freshcery.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly ApplicationDbContext _context;
        public CategoriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("UserId") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            if (HttpContext.Session.GetString("adminId") == null)
            {
                return RedirectToAction("Login", "Admins");
            }
            else
            {
                var categories = _context.Categories.ToList();
                return View(categories);

            }
        }

        public IActionResult Create()
        {
            if (HttpContext.Session.GetString("UserId") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            if (HttpContext.Session.GetString("adminId") == null)
            {
                return RedirectToAction("Login", "Admins");
            }

            return View();
        }

        [HttpPost]
        public IActionResult Create(Category category)
        {
            if (HttpContext.Session.GetString("UserId") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            if (HttpContext.Session.GetString("adminId") == null)
            {
                return RedirectToAction("Login", "Admins");
            }

            if (ModelState.IsValid)
            {
                category.CreatedAt = DateTime.Now;
                _context.Categories.Add(category);
                _context.SaveChanges();
                TempData["Message"] = "Create Category Complete";
                return RedirectToAction("Index");
            }
            TempData["Message"] = "All Field Are Required";
            return View(category);
        }

        [HttpGet]
        public IActionResult Update(int id)
        {
            if (HttpContext.Session.GetString("UserId") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            if (HttpContext.Session.GetString("adminId") == null)
            {
                return RedirectToAction("Login", "Admins");
            }

            var category = _context.Categories.Find(id);
            if (category == null)
            {
                TempData["Message"] = "Category not found.";
                return RedirectToAction("Index", "Categories");
            }
            else
            {
                return View(category);
            }
        }

        [HttpPost]
        public IActionResult Update(Category category)
        {
            if (HttpContext.Session.GetString("UserId") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            if (HttpContext.Session.GetString("adminId") == null)
            {
                return RedirectToAction("Login", "Admins");
            }

            if (ModelState.IsValid)
            {
                category.UpdateAt = DateTime.Now;
                category.UpdateBy = HttpContext.Session.GetString("adminname");
                _context.Categories.Update(category);
                _context.SaveChanges();
                TempData["Message"] = "Update Completed!";
                return RedirectToAction("Index");
            }
            TempData["Message"] = "All Field are required!";
            return View(category);
        }
    }
}