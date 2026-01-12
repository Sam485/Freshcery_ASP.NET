namespace Freshcery.Models.DTO
{
    public class OrderDTO
    {
        public int Id { get; set; }
        public string Address { get; set; }
        public float Price { get; set; }
        public int UserId { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Status { get; set; }

        public ICollection<OrderDetailDTO> OrderDetails { get; set; }

    }

    public class OrderDetailDTO
    {
        public int Id { get; set; }
        public int proId { get;set; }
        public int Quantity { get; set; }
        public float Price { get; set; }
        public ProductDTO product { get; set; }
    }
}
