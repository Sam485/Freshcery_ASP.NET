
using Freshcery.Models;
using Microsoft.EntityFrameworkCore;

namespace Freshcery.ViewModel
{
    public class ShopViewModel
    {
        public List<Category> Categories { get; set; }
        public List<Product> Products { get; set; }

        // Method to get products by category
        public async Task<List<Product>> GetProductsByCategoryAsync(int catId)
        {
            return Products
                .Where(p => p.CategoryId == catId && p.Status == 1) // Only active products (Status=1)
                .ToList();
        }

        // Discount calculation method (optional, can also be in the view)
        public string CalculateDiscountedPrice(int discount, double price)
        {
            return (price - (price * discount / 100)).ToString("F2");
        }
    }
}