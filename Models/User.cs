using System.ComponentModel.DataAnnotations;

namespace Freshcery.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Fullname { get; set; }

        [Required]
        [StringLength(200)]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [StringLength(200)]
        public string Username { get; set; }

        [Required]
        [StringLength(200)]
        public string Mypassword { get; set; }

        [StringLength(200)]
        public string Image { get; set; }
        public string? Address { get; set; }

        [StringLength(200)]
        public string? City { get; set; }

        [StringLength(200)]
        public string? Country { get; set; }
        public int? ZipCode { get; set; }
        public int? PhoneNumber { get; set; }
        public Int32? VerificationCode { get; set; }
        public DateTime CreatedAt { get; set; }

        // Navigation properties
        public ICollection<Order>? Orders { get; set; }
        public ICollection<Cart>? Carts { get; set; }
        public ICollection<OrderDetail>? OrderDetails { get; set; }

    }
}
