using Freshcery.Data;
namespace Freshcery.Services
{
    public class CartService
    {
        private readonly ApplicationDbContext _context;
        public CartService(ApplicationDbContext context)
        {
            _context = context;
        }
        public int CountItem(int id)
        {
            var cartItem = _context.Carts.Where(c => c.UserId == id).ToList();
            return cartItem == null ? 0 : cartItem.Count();
        }
    }
}
