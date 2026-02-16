using project.DTOs;

namespace project.Interfaces
{
    public interface IUserService
    {
        Task<IEnumerable<UserResponseWithOrdersDto?>> GetAllActiveUsers();
        Task<IEnumerable<UserResponseToProductDto?>> GetUsersByProduct(int productId);
        Task<UserResponseDto?> AddNewUser(UserRegisterDto user);
        Task<LoginResponseDto> Login(string email, string password);
    }
}
