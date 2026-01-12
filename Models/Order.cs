using System.ComponentModel.DataAnnotations;

namespace Freshcery.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Name { get; set; }

        [StringLength(200)]
        public string? CompanyName { get; set; }

        [StringLength(200)]
        public string Address { get; set; }

        [StringLength(200)]
        public string City { get; set; }

        [StringLength(200)]
        public string Country { get; set; }

        public string ZipCode { get; set; }

        [StringLength(200)]
        [EmailAddress]
        public string Email { get; set; }

        public string PhoneNumber { get; set; }

        public string? OrderNotes { get; set; }

        [StringLength(200)]
        public string Status { get; set; }

        public int IsPaid { get; set; }

        public float Price { get; set; }

        public int UserId { get; set; }

        public User User { get; set; }

        public DateTime CreatedAt { get; set; }

        [StringLength(200)]
        public string? UpdateBy { get; set; }

        [StringLength(200)]
        public DateTime? UpdateAt { get; set; }

        // Navigation property
        public ICollection<OrderDetail> OrderDetails { get; set; }
    }
}
