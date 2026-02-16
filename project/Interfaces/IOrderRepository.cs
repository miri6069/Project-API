using project.Models;

namespace project.Interfaces
{
    public interface IOrderRepository
    {
        //Task<IEnumerable<User?>> GetUsersByProduct(int productId);
        Task<Order> AddItemToOrder(int orderId, int productId, int quantity);
        Task<Order> GetOrderByUserId(int userId);
        Task<bool> CompleteOrder(int orderId);
        Task<Order> RemoveItemFromOrder(int orderId, int productId);
        Task<Order> IncreaseItemQuantity(int orderID, int productId);
        Task<Order> DecreaseItemQuantity(int orderID, int productId);
    }
}
