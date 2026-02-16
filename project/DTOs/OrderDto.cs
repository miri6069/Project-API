namespace project.DTOs
{
    public class OrderResponseDto
    {
        public int Id { get; set; }
        public decimal? TotalAmount { get; set; }
        public bool IsComplete { get; set; } = false;
        public List<OrderItemResponseDto> OrderItems { get; set; } = new List<OrderItemResponseDto>();
    }
    public class OrderItemResponseDto
    {
        public int ProductId { get; set; }
        public string? ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
    public class AddOrderItemDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }

}
