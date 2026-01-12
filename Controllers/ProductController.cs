using Freshcery.Data;
using Freshcery.Models;
using Freshcery.ViewModel;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static System.Net.Mime.MediaTypeNames;

namespace Freshcery.Controllers
{
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;
        public ProductController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        public IActionResult DetailProduct()
        {
            return View();
        }

        [HttpGet]
        public IActionResult DetailProduct(int id)
        {
            if (HttpContext.Session.GetString("UserId") == null)
            {
                return RedirectToAction("Login", "Auth");
            }
            else
            {
                var product = _context.Products.FirstOrDefault(i => i.Id == id && i.Status == 1);
                if (product == null)
                {
                    TempData["Message"] = "Product not found";
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    var relatedProduct = _context.Products.Where(p => p.CategoryId == product.CategoryId).ToList();
                    ProductDetailViewModel viewModel = new ProductDetailViewModel
                    {
                        product = product,
                        relatedProducts = relatedProduct
                    };
                    return View(viewModel);
                }
            }
        }

        [HttpPost]
        public IActionResult DetailProduct(int id, int pro_qty)
        {
            if (HttpContext.Session.GetString("UserId") == null)
            {
                return RedirectToAction("Login", "Auth");
            }
            else
            {
                var product = _context.Products.FirstOrDefault(p => p.Id == id);
                if (product == null)
                {
                    TempData["Message"] = "Product not found";
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    var addCart = new Cart
                    {
                        ProId = product.Id,
                        UserId = int.Parse(HttpContext.Session.GetString("UserId")),
                        ProQty = pro_qty,
                        Product = product,
                        CreatedAt = DateTime.Now,
                    };
                    _context.Carts.Add(addCart);
                    _context.SaveChanges();
                    TempData["Message"] = "Product Added To Cart";
                    return RedirectToAction("Index", "Home");
                }
            }


        }

        public IActionResult Cart()
        {
            if (HttpContext.Session.GetString("UserId") == null)
            {
                return RedirectToAction("Login", "Auth");
            }
            else
            {
                int userId = int.Parse(HttpContext.Session.GetString("UserId"));
                var cart = _context.Carts.Include(c => c.Product).Where(c => c.UserId == userId).ToList();
                if (cart == null)
                {
                    return View(new List<Cart>());
                }
                else
                {
                    return View(cart);
                }
            }
        }

        [HttpPost]
        public IActionResult Update(int id, int qty)
        {
            if (HttpContext.Session.GetString("UserId") == null)
            {
                return Json(new { success = false, message = "User not logged in" });
            }
            else
            {
                int userId = int.Parse(HttpContext.Session.GetString("UserId"));
                var existingPro = _context.Carts.FirstOrDefault(c => c.ProId == id && c.UserId == userId);
                if (existingPro == null)
                {
                    return Json(new { success = false, message = "Product not found!" });
                }
                else
                {
                    existingPro.ProQty = qty;
                    _context.SaveChanges();
                    return Json(new { success = true, message = "Quantity updated successfully" });
                }
            }
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            if (HttpContext.Session.GetString("UserId") == null)
            {
                return Json(new { success = false, message = "User not logged in" });
            }
            else
            {
                int userId = int.Parse(HttpContext.Session.GetString("UserId"));
                var existingPro = _context.Carts.FirstOrDefault(c => c.ProId == id && c.UserId == userId);
                if (existingPro == null)
                {
                    return Json(new { success = false, message = "Product not found!" });
                }
                else
                {
                    _context.Carts.Remove(existingPro);
                    _context.SaveChanges();
                    return Json(new { success = true, message = "Product removed from cart" });
                }
            }
        }

        public IActionResult CheckOut()
        {
            if (HttpContext.Session.GetString("UserId") == null)
            {
                return RedirectToAction("Login", "Auth");
            }
            else
            {
                int userId = int.Parse(HttpContext.Session.GetString("UserId"));
                var product = _context.Carts.Include(c => c.Product).Where(c => c.UserId == userId).ToList();
                if (product.Count > 0)
                {
                    return View(product);
                }
                else
                {
                    return RedirectToAction("Index", "Home");
                }
            }
        }

        [HttpPost]
        public IActionResult Checkout(string name,string lname,string company_name,string address,string city,string country,string zip_code,string email,string phone,string order_notes)
        {
            if(HttpContext.Session.GetString("UserId") == null)
            {
                return RedirectToAction("Login", "Auth");
            }
            else
            {
                int userId = int.Parse(HttpContext.Session.GetString("UserId"));
                var product = _context.Carts.Include(c => c.Product).Where(c => c.UserId == userId).ToList();
                if (!ModelState.IsValid)
                {
                    TempData["Message"]="All field are required!";
                    if (product.Count > 0) { 
                        return View(product); 
                    } else { 
                        return View(product); 
                    }

                }
                else
                {
                    float total =0;
                    if (product.Count > 0) {
                        foreach (var c in product)
                        {
                            total += (c.Product.Price*c.ProQty)-(c.Product.Price*c.ProQty*c.Product.Discount/100);
                        }
                    }
                    ;
                    Order order = new()
                    {
                        Name = name + lname,
                        CompanyName = company_name,
                        Address = address,
                        City = city,
                        Country = country,
                        ZipCode = zip_code,
                        Email = email,
                        PhoneNumber = phone,
                        OrderNotes = order_notes,
                        Status = "Sent to Admin",
                        IsPaid = 0,
                        Price  = total+20,
                        UserId = userId,
                        CreatedAt = DateTime.Now,
                    };
                    _context.Orders.Add(order);
                    _context.SaveChanges();
                    return RedirectToAction("Charge");
                }
            }
        }

        public IActionResult Charge()
        {
            if (HttpContext.Session.GetString("UserId") == null)
            {
                return RedirectToAction("Login", "Auth");
            }
            else
            {
                int userId = int.Parse(HttpContext.Session.GetString("UserId"));
                var data = _context.Orders.FirstOrDefault(c=>c.UserId == userId && c.IsPaid==0);
                if(data == null)
                {
                    TempData["Message"] = "Can't find any order";
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    return View(data);
                }
            }
        }

        public IActionResult Success()
        {
            if (HttpContext.Session.GetString("UserId") == null)
            {
                return RedirectToAction("Login", "Auth");
            }
            else
            {
                int userId = int.Parse((HttpContext.Session.GetString("UserId")));
                var dataCart = _context.Carts.Include(c => c.Product).Where(c => c.UserId == userId).ToList();
                var dataOrder = _context.Orders.FirstOrDefault(o=>o.UserId == userId && o.IsPaid==0);
                if (dataCart == null || dataOrder==null) {
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    foreach (var item in dataCart) {
                        var odt = new OrderDetail()
                        {
                            UserId = userId,
                            ProId = item.ProId,
                            OrderId = dataOrder.Id,
                            Quantity = item.ProQty,
                            Price = item.Product.Price,
                            Discount = item.Product.Discount,
                            SubTotal = (item.Product.Price * item.ProQty) - (item.Product.Price * item.ProQty * item.Product.Discount / 100),
                            CreatedAt = DateTime.Now,
                        };
                        _context.OrderDetails.Add(odt);
                        _context.Carts.Remove(item);
                    }
                    dataOrder.IsPaid = 1;
                    _context.SaveChanges();
                    return View();
                }
            }
        }

            
    }
}