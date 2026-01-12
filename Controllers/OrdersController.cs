using Freshcery.Data;
using Freshcery.Models;
using Freshcery.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Freshcery.Controllers
{
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _context;
        public OrdersController(ApplicationDbContext context)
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
                return RedirectToAction("Login", "Admin");
            }
            else
            {
                var orders = _context.Orders.ToList();
                return View(orders);
            }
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
                return RedirectToAction("Login", "Admin");
            }
            else
            {
                var order = _context.Orders.Find(id);
                if (order == null)
                {
                    TempData["Message"] = "Order not found.";
                    return RedirectToAction("Index", "Orders");
                }
                else
                {
                    return View(order);

                }
            }
        }

        [HttpPost]
        public IActionResult Update(Order order)
        {
            if (HttpContext.Session.GetString("UserId") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            if (HttpContext.Session.GetString("adminId") == null)
            {
                return RedirectToAction("Login", "Admin");
            }
            else
            {
                    var existingOrder = _context.Orders.Find(order.Id);
                    if (existingOrder != null)
                    {
                        existingOrder.Status = order.Status;
                        existingOrder.UpdateAt = DateTime.Now;
                        existingOrder.UpdateBy = HttpContext.Session.GetString("adminname");
                        _context.SaveChanges();
                        TempData["Message"] = "Order updated successfully.";
                    }
                return RedirectToAction("Index");
            }
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            if (HttpContext.Session.GetString("UserId") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            if (HttpContext.Session.GetString("adminId") == null)
            {
                return RedirectToAction("Login", "Admin");
            }
            else
            {
                var order = _context.Orders.Find(id);
                if (order == null)
                {
                    TempData["Message"] = "Order not found.";
                    return RedirectToAction("Index", "Orders");
                }
                else
                {
                    var orderItems = _context.OrderDetails.Include(o => o.Product)
                        .Where(od => od.OrderId == id)
                        .ToList();
                    ODViewModel viewmodel = new ODViewModel
                    {
                        order = order,
                        orderDetails = orderItems
                    };
                    return View(viewmodel);
                }
            }
        }
    }
}