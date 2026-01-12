using System.ComponentModel.DataAnnotations;

namespace Freshcery.Models
{
    public class Admin
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Adminname { get; set; }

        [Required]
        [StringLength(200)]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [StringLength(200)]
        public string Mypassword { get; set; }

        [StringLength(200)]
        public string Position { get; set; }
        public int Status { get; set; }
        public DateTime CreatedAt { get; set; }

    }
}
