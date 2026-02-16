using project.Models;
using System.ComponentModel.DataAnnotations;

namespace project.DTOs
{
    public class ProductResponseDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int NumOfBuyers { get; set; }
        public int CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public int? SponsorId { get; set; }
        public string? SponsorName { get; set; }
        public string? ImageUrl { get; set; }

    }
    public class ProductCreateDto
    {
        [Required]
        [MinLength(3)]
        public string? Name { get; set; }
        [Required]
        [MaxLength(500)]
        public string? Description { get; set; }
        [Required]
        public decimal Price { get; set; }

        [Required]
        public int CategoryId { get; set; }
        [Required]
        public int? SponsorId { get; set; }
        public string? ImageUrl { get; set; }

    }
    public class ProductUpdateDto
    {
        [Required]
        [MinLength(3)]
        public string? Name { get; set; }
        [Required]
        [MaxLength(500)]
        public string? Description { get; set; }
        [Required]
        public decimal? Price { get; set; }
        [Required]
        public int CategoryId { get; set; }
        [Required]
        public int? SponsorId { get; set; }
        public string? ImageUrl { get; set; }

    }
    public class ProductStatusDto
    {
        public int ProductId { get; set; }
        public string? ProductName { get; set; }
        public int NumOfBuyers { get; set; }
        public decimal? TotalRevenue { get; set; }
    }
    //public class RelatedOrdersDto
    //{
    //    public int? OrderId { get; set; }
    //    public int Quantity { get; set; }
    //    public string? CustomerName { get; set; }
    //    public decimal? Price { get; set; }
    //    public decimal? Subtotal { get; set; }
    //}
    public class ProductWithBuyersDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public decimal TotalRevenue { get; set; }
        public IEnumerable<UserResponseToProductDto>? Buyers { get; set; }
    }
}
