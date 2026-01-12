using Freshcery.Models;
namespace Freshcery.ViewModel
{
    public class ProductDetailViewModel
    {
        public Product? product { get;set; }
        public List<Product>? relatedProducts { get; set; }
        public int valid { get; set; }

        public string CalculateDiscountedPrice(int discount, double price)
        {
            return (price - (price * discount / 100)).ToString("F2");
        }
    }
}
