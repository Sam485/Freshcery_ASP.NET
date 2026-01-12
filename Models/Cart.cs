using System.ComponentModel.DataAnnotations;

namespace Freshcery.Models
{
    public class Cart
    {
        public int Id { get; set; }
        public int ProId { get; set; }

        public int UserId { get; set; }

        public User user { get; set; }

        public int ProQty   { get; set; }
        public DateTime CreatedAt { get; set; }

        // Navigation property
        public Product Product { get; set; }

    }
}
