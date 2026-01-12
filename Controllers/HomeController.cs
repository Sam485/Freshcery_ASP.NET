using System.Diagnostics;
using Freshcery.Data;
using Freshcery.Models;
using Freshcery.Services;
using Freshcery.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace Freshcery.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;
        private readonly EmailService _emailService;
        public HomeController(ApplicationDbContext context, ILogger<HomeController> logger, EmailService emailService)
        {
            _context = context;
            _logger = logger;
            _emailService = emailService;
        }

        public IActionResult Index()
        {
            HttpContext.Session.SetString("Switch", "0");
            List<Category> categories = _context.Categories.ToList();
            return View(categories);
        }

        public IActionResult Change()
        {
            if (HttpContext.Session.GetString("UserId") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            if (HttpContext.Session.GetString("Switch") == "0")
            {
                HttpContext.Session.SetString("Switch", "1");
                return RedirectToAction("Login", "Admins");
            }
            else
            {
                HttpContext.Session.SetString("Switch", "0");
                return RedirectToAction("Index", "Home");
            }

        }

        public async Task<IActionResult> ShopAsync()
        {
            if (HttpContext.Session.GetString("UserId") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var userId = HttpContext.Session.GetString("UserId");
            var order = _context.Orders.Include(o => o.OrderDetails)
                .FirstOrDefault(o => o.UserId == int.Parse(userId) && o.IsPaid == 0);
            if (order != null)
            {
                _context.Orders.Remove(order);
                _context.SaveChanges();
            }
            var model = new ShopViewModel
            {
                Categories = await _context.Categories.ToListAsync(),
                Products = await _context.Products.Where(p => p.Status == 1).ToListAsync()
            };
            return View(model);
        }

        public IActionResult Privacy()
        {
            if (HttpContext.Session.GetString("UserId") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            return View();
        }

        public IActionResult nf()
        {
            if (HttpContext.Session.GetString("UserId") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            return View();
        }

        public IActionResult About()
        {
            if (HttpContext.Session.GetString("UserId") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            return View();
        }

        public IActionResult Contact()
        {
            if (HttpContext.Session.GetString("UserId") == null)
            {
                return RedirectToAction("login", "Auth");
            }
            else
            {
                var user = _context.Users.FirstOrDefault(u => u.Id == int.Parse(HttpContext.Session.GetString("UserId")));
                if (user == null)
                {
                    return RedirectToAction("login", "Auth");
                }
                else
                {
                    return View(user);

                }
            }

        }

        [HttpPost]
        public async Task<IActionResult> Contact(string fullname, string email, string Message)
        {
            if (HttpContext.Session.GetString("UserId") == null)
            {
                return RedirectToAction("login", "Auth");
            }
            else
            {
                if (fullname == null || email == null || Message == null)
                {
                    TempData["Message"] = "Please fill all the fields.";
                    return View();
                }
                else
                {
                    await _emailService.SentFeedBackEmailAsync(fullname, email, Message);
                    TempData["Message"] = "Your message has been sent successfully.";
                    return RedirectToAction("Index", "Home");
                }
            }


        }

        public IActionResult term()
        {
            if (HttpContext.Session.GetString("UserId") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            return View();
        }

        public IActionResult Policy()
        {
            if (HttpContext.Session.GetString("UserId") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            return View();
        }

        public IActionResult Faq()
        {
            if (HttpContext.Session.GetString("UserId") == null)
            {
                return RedirectToAction("Login", "Auth");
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

            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}