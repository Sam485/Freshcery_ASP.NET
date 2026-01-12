using System.Reflection.Metadata;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.Web.Helpers;
using Freshcery.Data;
using Freshcery.Models;
using Freshcery.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Freshcery.Controllers
{
    public class AuthController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly EmailService _emailService;

        public object Session { get; private set; }

        public AuthController(ApplicationDbContext context, EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        public IActionResult login()
        {
            // If user is already logged in, redirect to home
            if (HttpContext.Session.GetString("UserId") != null)
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> login(string email, string password)
        {
            // If user is already logged in, redirect to home
            if (HttpContext.Session.GetString("UserId") != null)
            {
                return RedirectToAction("Index", "Home");
            }

            var user = _context.Users.FirstOrDefault(u => u.Email == email);
            if (user == null)
            {
                return View();
            }
            else
            {
                if (Crypto.VerifyHashedPassword(user.Mypassword, password))
                {
                    var verificationCode = RandomNumberGenerator.GetInt32(100000, 999999);
                    HttpContext.Session.SetString("VerificationCode", verificationCode.ToString());
                    HttpContext.Session.SetString("email", email);
                    await _emailService.SendVerificationEmailAsync(user.Email.ToString(), verificationCode.ToString());

                    return RedirectToAction("Verify", "Auth");
                }
                else
                {
                    TempData["Message"] = ("Invalid email or password.");
                    return View();
                }
            }
        }

        public IActionResult Verify()
        {
            // If user is already logged in, redirect to home
            if (HttpContext.Session.GetString("UserId") != null)
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        [HttpPost]
        public IActionResult Verify(Int32 code)
        {
            // If user is already logged in, redirect to home
            if (HttpContext.Session.GetString("UserId") != null)
            {
                return RedirectToAction("Index", "Home");
            }

            // Check if the user is logged in
            var user = _context.Users.FirstOrDefault(u => u.Email == HttpContext.Session.GetString("email"));
            if (user == null)
            {
                return RedirectToAction("login");
            }
            else
            {
                if (Int32.Parse(HttpContext.Session.GetString("VerificationCode")) == code)
                {
                    HttpContext.Session.Remove("email");
                    HttpContext.Session.Remove("VerificationCode");
                    // Set user as logged in (you can use a cookie or session variable)
                    HttpContext.Session.SetString("UserId", user.Id.ToString());
                    HttpContext.Session.SetString("username", user.Username);
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    TempData["Message"] = ("Invalid verification code.");
                    return View();
                }
            }

        }

        public IActionResult register()
        {
            // If user is already logged in, redirect to home
            if (HttpContext.Session.GetString("UserId") != null)
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        [HttpPost]
        public IActionResult register(User user, string confirm_password)
        {
            // If user is already logged in, redirect to home
            if (HttpContext.Session.GetString("UserId") != null)
            {
                return RedirectToAction("Index", "Home");
            }

            var existingUser = _context.Users.FirstOrDefault(u => u.Email == user.Email);
            if (existingUser != null)
            {
                return RedirectToAction("login");
            }
            else
            {
                if (user.Mypassword != confirm_password)
                {
                    TempData["Message"] = ("Passwords do not match.");
                    return View(user);
                }
                else
                {
                    user.CreatedAt = DateTime.Now;
                    user.Mypassword = Crypto.HashPassword(user.Mypassword);
                    _context.Users.Add(user);
                    _context.SaveChanges();
                    return RedirectToAction("login");
                }
            }

        }
    }
}