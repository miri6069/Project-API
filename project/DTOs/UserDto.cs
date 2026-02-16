using project.Models;
using System.ComponentModel.DataAnnotations;

namespace project.DTOs
{
    public class UserResponseDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }

    }
    public class UserResponseWithOrdersDto
    {
        public int Id { get; set; }
        public string? FirstName { get; set; } = string.Empty;
        public string? LastName { get; set; } = string.Empty;
        public string? Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public ICollection<OrderResponseDto> Orders { get; set; }
    }
    public class UserResponseToProductDto
    {
        public int Id { get; set; }
        public string? FirstName { get; set; } = string.Empty;
        public string? LastName { get; set; } = string.Empty;
        public string? Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public int Quntity { get; set; }
    }
    public class  UserRegisterDto
    {
        [Required(ErrorMessage = "שם פרטי הוא שדה חובה")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "שם פרטי חייב להיות בין 2 ל-50 תווים")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "שם משפחה הוא שדה חובה")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "שם משפחה חייב להיות בין 2 ל-50 תווים")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "כתובת אימייל היא שדה חובה")]
        [EmailAddress(ErrorMessage = "כתובת אימייל לא תקינה")]
        public string Email { get; set; } = string.Empty;

        [Phone(ErrorMessage = "מספר טלפון לא תקין")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "מספר טלפון חייב להכיל 10 ספרות")]
        public string? Phone { get; set; }

        [Required(ErrorMessage = "סיסמה היא שדה חובה")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "הסיסמה חייבת להכיל לפחות 6 תווים")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).+$",
            ErrorMessage = "הסיסמה חייבת לכלול אות גדולה, אות קטנה ומספר")]
        public string? Password { get; set; }

    }
    public class UserLoginDto
    {
        [Required(ErrorMessage = "כתובת אימייל היא שדה חובה")]
        [EmailAddress(ErrorMessage = "כתובת אימייל לא תקינה")]
        public string Email { get; set; } = string.Empty;
        [Required(ErrorMessage = "סיסמה היא שדה חובה")]
        public string? Password { get; set; }
    }
    public class LoginResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public string TokenType { get; set; } = "Bearer";
        public int ExpiresIn { get; set; }
        public UserResponseDto User { get; set; } = null!;
    }
}
