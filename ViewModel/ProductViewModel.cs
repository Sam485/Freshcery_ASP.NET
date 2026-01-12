using Freshcery.Models;

namespace Freshcery.ViewModel
{
    public class ProductViewModel
    {
        public Product product { get; set; }
        public List<Category>? categories { get; set; }
    }
}
