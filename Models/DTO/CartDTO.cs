namespace Freshcery.Models.DTO
{
    public class CartDTO
    {
        public int Id { get; set; }
        public int userId { get; set; }
        public int proId { get; set; }
        public int proQty { get; set; }
        public ProductDTO Product { get; set; }
    }

    public class ProductDTO
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public float Price { get; set; }
        public string Image { get; set; }
        // Add other properties you need, but exclude navigation properties that cause cycles
    }
}
