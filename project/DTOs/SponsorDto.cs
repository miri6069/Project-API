using System.ComponentModel.DataAnnotations;

namespace project.DTOs
{

       public class SponsorResponseDto
        {
            public int Id { get; set; }
            public string FullName { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public List<ProductResponseDto> Products { get; set; } = new List<ProductResponseDto>();
        } 
        public class SponsorCreateDto
        {
        [Required]
        [MinLength(3)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(100)]
        public string Email { get; set; } = string.Empty;
        }
    public class SponsorUpdateDto
    {
        [Required]
        [MinLength(3)]
        public string FullName { get; set; } = string.Empty;
        [Required]
        [EmailAddress]
        [MaxLength(100)]
        public string Email { get; set; } = string.Empty;
    }
}
