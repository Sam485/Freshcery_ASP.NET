using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Freshcery.Data;
using Freshcery.Models;
using Freshcery.Models.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Freshcery.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CartsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Carts
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CartDTO>>> GetCarts()
        {
            var carts = await _context.Carts
                .Include(c => c.Product)
                .ToListAsync();

            var cartDtos = carts.Select(c => new CartDTO
            {
                Id = c.Id,
                userId = c.UserId,
                proId = c.ProId,
                proQty = c.ProQty,
                Product = new ProductDTO
                {
                    Id = c.Product.Id,
                    Title = c.Product.Title,
                    Price = c.Product.Price,
                    Image = c.Product.Image,
                    // Map other properties you need
                }
            }).ToList();

            return Ok(cartDtos);
        }

        // GET: api/Carts/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Cart>> GetCart(int id)
        {
            var cart = await _context.Carts.FindAsync(id);

            if (cart == null)
            {
                return NotFound();
            }

            return cart;
        }

        // PUT: api/Carts/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCart(int id, Cart cart)
        {
            if (id != cart.Id)
            {
                return BadRequest();
            }

            _context.Entry(cart).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CartExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Carts
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Cart>> PostCart(CartDTO cart)
        {
            var product = _context.Products.Find(cart.Product.Id);
            if (product == null)
            {
                return NotFound();
            }
            else
            {
                var addCart = new Cart
                {
                    ProId = product.Id,
                    UserId = cart.userId,
                    ProQty = cart.proQty,
                    Product = product,
                    CreatedAt = DateTime.Now,
                };
                _context.Carts.Add(addCart);
                await _context.SaveChangesAsync();
                return CreatedAtAction("GetCart", new { id = cart.Id }, cart);
            }




        }

        // DELETE: api/Carts/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCart(int id)
        {
            var cart = await _context.Carts.FindAsync(id);
            if (cart == null)
            {
                return NotFound();
            }

            _context.Carts.Remove(cart);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CartExists(int id)
        {
            return _context.Carts.Any(e => e.Id == id);
        }
    }
}
