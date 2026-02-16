namespace project.Models
{
    public class Order
    {
        public int Id { get; set; }
        public decimal? TotalAmount {  get; set; }
        public bool IsComplete { get; set; }=false;
        public User? User { get; set; }
        public int? UserId { get; set; }
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    }
}
