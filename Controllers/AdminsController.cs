using Microsoft.AspNetCore.Mvc;
using Freshcery.Models;
using Freshcery.Data;
using System.Web.Helpers;

namespace Freshcery.Controllers
{
    public class AdminsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminsController(ApplicationDbContext context)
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

            // This action would typically retrieve a list of admins from the database
            var admins = _context.Admins.ToList();
            return View(admins);
        }

        public IActionResult Login()
        {
            // This action would typically render a login view
            // Don't add authentication check here - users need to access this to log in
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            // Don't add authentication check here - this is the login processing action
            var admin = _context.Admins.FirstOrDefault(a => a.Email == email);
            if (admin == null)
            {
                TempData["Message"] = "Admin not found.";
                return View();
            }
            else
            {
                if (Crypto.VerifyHashedPassword(admin.Mypassword, password))
                {
                    HttpContext.Session.SetString("adminname", admin.Adminname);
                    HttpContext.Session.SetString("adminId", admin.Id.ToString());
                    HttpContext.Session.SetString("position", admin.Position);
                    return RedirectToAction("Index", "AdminHome");
                }
                else
                {
                    TempData["Message"] = "Invalid password.";
                    return View();
                }
            }
        }

        public IActionResult LogOut()
        {
            if (HttpContext.Session.GetString("UserId") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            if (HttpContext.Session.GetString("adminId") == null)
            {
                return RedirectToAction("Login", "Admins");
            }

            HttpContext.Session.Remove("adminname");
            HttpContext.Session.Remove("adminId");
            return RedirectToAction("Login", "Admins");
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

            var admin = _context.Admins.Find(id);
            if (admin == null)
            {
                return NotFound();
            }
            return View(admin);
        }

        [HttpPost]
        public IActionResult Update(Admin admin)
        {
            if (HttpContext.Session.GetString("UserId") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            if (HttpContext.Session.GetString("adminId") == null)
            {
                return RedirectToAction("Login", "Admins");
            }

            var adminexist = _context.Admins.Find(admin.Id);
            if (adminexist == null)
            {
                return NotFound();
            }
            else
            {
                adminexist.Adminname = admin.Adminname;
                adminexist.Email = admin.Email;
                if (!string.IsNullOrEmpty(admin.Mypassword))
                {
                    // Hash the new password before saving
                    adminexist.Mypassword = Crypto.HashPassword(admin.Mypassword);
                }
                adminexist.Position = admin.Position;
                _context.Admins.Update(adminexist);
                _context.SaveChanges();
                TempData["Message"] = "Admin updated successfully.";
                return RedirectToAction("Index", "Admins");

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
        public IActionResult Create(Admin admin)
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
                // Hash the password before saving
                admin.Mypassword = Crypto.HashPassword(admin.Mypassword);
                admin.CreatedAt = DateTime.Now;
                admin.Status = 1;
                _context.Admins.Add(admin);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            TempData["Message"] = "All field are required";
            return View(admin);
        }

        [HttpGet]
        public IActionResult Status(int id)
        {
            if (HttpContext.Session.GetString("UserId") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            if (HttpContext.Session.GetString("adminId") == null)
            {
                return RedirectToAction("Login", "Admins");
            }

            var admin = _context.Admins.Find(id);
            if (admin == null)
            {
                TempData["Message"] = "Admin not found.";
                return RedirectToAction("Index", "Admins");
            }
            // Toggle the status
            admin.Status = admin.Status == 1 ? 0 : 1;
            _context.Admins.Update(admin);
            _context.SaveChanges();
            TempData["Message"] = admin.Status == 1 ? "Admin activated successfully." : "Admin deactivated successfully.";
            return RedirectToAction("Index", "Admins");
        }
    }
}