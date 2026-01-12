using System.Diagnostics;
using Freshcery.Data;
using Freshcery.Models;
using Freshcery.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace Freshcery.Controllers
{
    public class AdminHomeController : Controller
    {
        private readonly ILogger<AdminHomeController> _logger;
        private readonly ApplicationDbContext _context;

        public AdminHomeController(ILogger<AdminHomeController> logger, ApplicationDbContext context)
        {
            _context = context;
            _logger = logger;
        }
        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("UserId") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            // Check if the admin is logged in
            if (HttpContext.Session.GetString("adminname") == null)
            {
                return RedirectToAction("Login", "Admins");
            }
            else
            {
                var allprodocuts = _context.Products.Count();
                var allorders = _context.Orders.Count();
                var allcategories = _context.Categories.Count();
                var alladmins = _context.Admins.Count();
                IndexViewModel model = new IndexViewModel
                {
                    allprodocuts = allprodocuts,
                    allorders = allorders,
                    allcategories = allcategories,
                    alladmins = alladmins
                };
                return View(model);

            }
        }

        public IActionResult Privacy()
        {
            if (HttpContext.Session.GetString("UserId") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            if (HttpContext.Session.GetString("adminname") == null)
            {
                return RedirectToAction("Login", "Admins");
            }

            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            if (HttpContext.Session.GetString("UserId") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            if (HttpContext.Session.GetString("adminname") == null)
            {
                return RedirectToAction("Login", "Admins");
            }

            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}