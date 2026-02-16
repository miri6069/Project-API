using Microsoft.EntityFrameworkCore;
using project.Data;
using project.Interfaces;
using project.Models;

namespace project.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;
        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<User?>> GetAllActiveUsers()
        {
            return await _context.Users.Include(u => u.Orders).ThenInclude(o => o.OrderItems).ThenInclude(oi => oi.Product)
                .Where(u => u.Orders.Any(x=>x.IsComplete))
                
                .ToListAsync();
        }
        public async Task<IEnumerable<User?>> GetUsersByProduct(int productId)
        {
            return await _context.Users
                .Include(o=>o.Orders)
                 .ThenInclude(oi=>oi.OrderItems)
                 .Where(u=>u.Orders.Any(o => o.IsComplete && o.OrderItems.Any(oi => oi.ProductId == productId)))
                 .ToListAsync();
        }
        public async Task<User> AddNewUser(User user)
        {
            user.Orders = new List<Order>
            {
                new Order { IsComplete = false, TotalAmount = 0, User = user, UserId = user.Id, OrderItems = new List<OrderItem>()
                }

            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }
        public async Task<bool> IsEmailExistsAsync(string email)
        {
            // פונקציית עזר לבדוק אם המייל תפוס לפני השמירה
            return await _context.Users.AnyAsync(u => u.Email == email);
        }
        public async Task<User?> GetUserByEmailAsync(string email)
        {
             return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

    }
}
