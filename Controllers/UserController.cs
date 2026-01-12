using Freshcery.Data;
using Freshcery.Models;
using Freshcery.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Freshcery.Controllers
{
    public class UserController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UserController(ApplicationDbContext conetxt)
        {
            _context = conetxt;
        }
        public IActionResult setting()
        {
            if(HttpContext.Session.GetString("UserId") == null)
            {
                return RedirectToAction("login", "auth");
            }
            else
            {
                var user = _context.Users.FirstOrDefault(u => u.Id == int.Parse(HttpContext.Session.GetString("UserId")));

                return View(user);

            }
        }

        [HttpPost]
        public IActionResult setting(User user)
        {
            if(HttpContext.Session.GetString("UserId") == null)
            {
                return RedirectToAction("login", "auth");
            }
            else
            {
                var existingUser = _context.Users.FirstOrDefault(u => u.Id == int.Parse(HttpContext.Session.GetString("UserId")));
                if (existingUser != null)
                {
                    existingUser.Fullname = user.Fullname;
                    existingUser.Address = user.Address;
                    existingUser.City = user.City;
                    existingUser.Country = user.Country;
                    existingUser.ZipCode = user.ZipCode;
                    existingUser.PhoneNumber = user.PhoneNumber;
                }
                _context.SaveChanges();
                return RedirectToAction("index", "home");
            }
                
        }

        [HttpGet]
        public async Task<IActionResult> OrderDetailed(int id)
        {
            if(HttpContext.Session.GetString("UserId") == null)
            {
                return RedirectToAction("login", "auth");
            }
            else
            {
                // Get order first since this is the main entity
                var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == id);

                if (order == null)
                {
                    return NotFound();
                }

                // Then get the details (could also use Include if you have navigation properties)
                var orderDetails = await _context.OrderDetails.Include(od => od.Product)
                    .Where(od => od.OrderId == id)
                    .ToListAsync();

                var viewModel = new OrderdetailViewModel
                {
                    orderDetails = orderDetails,  // PascalCase property name
                    order = order                // PascalCase property name
                };

                return View(viewModel);
            }
                
        }
        public IActionResult transaction()
        {
            if(HttpContext.Session.GetString("UserId") == null)
            {
                return RedirectToAction("login", "auth");
            }
            else
            {
                List<Order> orders = _context.Orders
                    .Where(o => o.UserId == int.Parse(HttpContext.Session.GetString("UserId"))&& o.IsPaid==1)
                    .ToList();
                return View(orders);
            }
                
        }

        public IActionResult logout()
        {
            HttpContext.Session.Remove("username");
            HttpContext.Session.Remove("UserId");
            return RedirectToAction("index", "home");
        }
    }
}
