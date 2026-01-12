using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Freshcery.Data;
using Freshcery.Models;
using Freshcery.Models.DTO;

namespace Freshcery.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public OrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Orders
        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderDTO>>> GetOrders()
        {
            var data = await _context.Orders
                .Include(e => e.OrderDetails)
                    .ThenInclude(od => od.Product) // Include the Product for each OrderDetail
                .ToListAsync();

            var orderDtos = data.Select(c => new OrderDTO
            {
                Id = c.Id,
                Address = c.Address, // Match the corrected property name
                Price = c.Price,
                UserId = c.UserId,
                CreatedAt = c.CreatedAt,
                Status = c.Status,
                OrderDetails = c.OrderDetails.Select(od => new OrderDetailDTO
                {
                    Id = od.Id,
                    proId = od.ProId, // Match the corrected property name
                    Quantity = od.Quantity,
                    Price = od.Price,
                    product = new ProductDTO
                    {
                        Id = od.Product.Id,
                        Title = od.Product.Title,
                        Image = od.Product.Image,
                        Price = od.Product.Price,
                    }
                }).ToList()
            });

            return Ok(orderDtos); // Wrap in Ok() for proper ActionResult
        }

        // GET: api/Orders/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Order>> GetOrder(int id)
        {
            var order = await _context.Orders.FindAsync(id);

            if (order == null)
            {
                return NotFound();
            }

            return order;
        }

        // PUT: api/Orders/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutOrder(int id, Order order)
        {
            if (id != order.Id)
            {
                return BadRequest();
            }

            _context.Entry(order).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!OrderExists(id))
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

        // POST: api/Orders
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Order>> PostOrder(Order order)
        {
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetOrder", new { id = order.Id }, order);
        }

        // DELETE: api/Orders/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }

            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool OrderExists(int id)
        {
            return _context.Orders.Any(e => e.Id == id);
        }
    }
}
