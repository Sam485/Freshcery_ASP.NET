using Freshcery.Models;

namespace Freshcery.ViewModel
{
    public class ODViewModel
    {
        public Order order { get; set; }
        public List<OrderDetail> orderDetails { get; set; }
    }
}
