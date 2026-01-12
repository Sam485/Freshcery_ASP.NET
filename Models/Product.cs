using System.ComponentModel.DataAnnotations;

namespace Freshcery.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        public string Description { get; set; }

        [Range(0.01f, float.MaxValue)]
        public float Price { get; set; }

        [Range(0, 100)]
        public int Discount { get; set; }

        [Range(0, int.MaxValue)]
        public int Quantity { get; set; }

        [StringLength(200)]
        public string ExpDate { get; set; }

        public int CategoryId { get; set; }

        public int Status { get; set; }

        public DateTime? CreatedAt { get; set; }

        [StringLength(200)]
        public string? UpdateBy { get; set; }

        public DateTime? UpdateAt { get; set; }  // Removed StringLength

        [StringLength(200)]
        public string? Image { get; set; }

        // Navigation properties
        public Category? Category { get; set; }
        public ICollection<OrderDetail>? OrderDetails { get; set; }
        public ICollection<Cart>? Carts { get; set; }
    }
}