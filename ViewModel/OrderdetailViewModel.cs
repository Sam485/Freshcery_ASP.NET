using Freshcery.Models;
namespace Freshcery.ViewModel
{
    public class OrderdetailViewModel
    {
        public Order order { get; set; }
        public List<OrderDetail> orderDetails { get; set; }

        public string CalculateSubTotal(double price)
        {
            return (price - 20).ToString("F2");
        }
    }
}
