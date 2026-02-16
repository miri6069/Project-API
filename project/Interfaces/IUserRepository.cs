using project.Models;

namespace project.Interfaces
{
    public interface IUserRepository
    {
        Task<IEnumerable<User?>> GetAllActiveUsers();
        Task<IEnumerable<User?>> GetUsersByProduct(int productId);
        Task<User> AddNewUser(User user);
        Task<bool> IsEmailExistsAsync(string email);
        Task<User?> GetUserByEmailAsync(string email);
    }
}
