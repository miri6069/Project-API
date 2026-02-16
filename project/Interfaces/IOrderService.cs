using project.DTOs;

namespace project.Interfaces
{
    public interface IOrderService
    {
        //Task<IEnumerable<UserResponseDto?>> GetUsersByProduct(int productId);
        //Task<IEnumerable<UserResponseDto?>> GetUsersByProduct(int productId);
        Task AddItemToOrder(int userId, AddOrderItemDto orderItem);
        Task<OrderResponseDto?> GetOrderByUserId(int userId);
        Task<bool> CompleteOrder(int userId);
        Task<OrderResponseDto> RemoveItemFromOrder(int orderId, int productId);
        Task<OrderResponseDto> IncreaseItemQuantity(int orderId, int productId);
        Task<OrderResponseDto> DecreaseItemQuantity(int orderId, int productId);
    }
}
