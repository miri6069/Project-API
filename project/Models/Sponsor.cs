namespace project.Models
{
    public class Sponsor
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
