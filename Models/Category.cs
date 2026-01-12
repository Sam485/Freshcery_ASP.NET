using System.ComponentModel.DataAnnotations;

namespace Freshcery.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Name { get; set; }

        [StringLength(200)]
        public string? Image { get; set; }

        [StringLength(200)]
        public string Icon { get; set; }

        [StringLength(200)]
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }

        [StringLength(200)]
        public string? UpdateBy { get; set; }

        [StringLength(200)]
        public DateTime? UpdateAt { get; set; }

        // Navigation property
        public ICollection<Product>? Products { get; set; }

    }
}