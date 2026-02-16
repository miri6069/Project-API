using Microsoft.AspNetCore.Mvc;
using project.DTOs;
using project.Interfaces;
using project.Models;

namespace project.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IProductRepository _productRepository;
        public OrderService(IOrderRepository orderRepository,IProductRepository productRepository)
        {
            _orderRepository = orderRepository;
            _productRepository = productRepository;
        }
        //public async Task<IEnumerable<UserResponseDto?>> GetUsersByProduct(int productId)
        //{
        //    var product = await _productRepository.GetProductByIdAsync(productId);
        //    if (product == null)
        //        throw new Exception("product not found");
        //    var users = await _orderRepository.GetUsersByProduct(productId);
        //    return users.Select(MapToResponseDto);
        //}
        private static UserResponseDto MapToResponseDto(User? user)
        {
            return new UserResponseDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Phone = user.PhoneNumber
            };

        }
        public async Task AddItemToOrder(int userId,AddOrderItemDto orderItem)
        {
            var order = await _orderRepository.GetOrderByUserId(userId);
            if (order == null)
            {
                throw new Exception("Order not found");
            }
            await _orderRepository.AddItemToOrder(order.Id, orderItem.ProductId, orderItem.Quantity);
        }
        public async Task<OrderResponseDto?> GetOrderByUserId(int userId)
        {
            var order = await _orderRepository.GetOrderByUserId(userId);
            if (order == null)
                return null;
            return new OrderResponseDto
            {
                Id = order.Id,
                IsComplete = order.IsComplete,
                TotalAmount = order.OrderItems.Sum(item=>item.UnitPrice*item.Quantity),
                OrderItems = order.OrderItems.Select(oi => new OrderItemResponseDto
                {
                    ProductId = (int)oi.ProductId,
                    Quantity = oi.Quantity,
                    UnitPrice = oi.UnitPrice,
                    ProductName = oi.Product.Name,
                }).ToList()
            };
        }
        public async Task<bool> CompleteOrder(int userId)
        {
            var order =  await _orderRepository.GetOrderByUserId(userId);
            if (order == null)
                throw new Exception("Order not found");
            return await _orderRepository.CompleteOrder(order.Id);
        }
        public async Task<OrderResponseDto> RemoveItemFromOrder(int orderId, int productId)
        {
            var updatedOrder = await _orderRepository.RemoveItemFromOrder(orderId, productId);
            return new OrderResponseDto
            {
                Id = updatedOrder.Id,
                IsComplete = updatedOrder.IsComplete,
                TotalAmount = updatedOrder.TotalAmount,
                OrderItems = updatedOrder.OrderItems.Select(oi => new OrderItemResponseDto
                {
                    ProductId = (int)oi.ProductId,
                    Quantity = oi.Quantity,
                    UnitPrice = oi.UnitPrice,
                    ProductName = oi.Product.Name
                }).ToList()
            };
        }
        public async Task<OrderResponseDto> IncreaseItemQuantity(int orderId, int productId)
        {
            var updatedOrder = await _orderRepository.IncreaseItemQuantity(orderId, productId);
            return new OrderResponseDto
            {
                Id = updatedOrder.Id,
                IsComplete = updatedOrder.IsComplete,
                TotalAmount = updatedOrder.OrderItems.Sum(item => item.UnitPrice * item.Quantity),
                OrderItems = updatedOrder.OrderItems.Select(oi => new OrderItemResponseDto
                {
                    ProductId = (int)oi.ProductId,
                    Quantity = oi.Quantity,
                    UnitPrice = oi.UnitPrice,
                    ProductName = oi.Product.Name
                }).ToList()
            };
        }
        public async Task<OrderResponseDto> DecreaseItemQuantity(int orderId, int productId)
        {
            var updatedOrder = await _orderRepository.DecreaseItemQuantity(orderId, productId);
            return new OrderResponseDto
            {
                Id = updatedOrder.Id,
                IsComplete = updatedOrder.IsComplete,
                TotalAmount = updatedOrder.OrderItems.Sum(item => item.UnitPrice * item.Quantity),
                OrderItems = updatedOrder.OrderItems.Select(oi => new OrderItemResponseDto
                {
                    ProductId = (int)oi.ProductId,
                    Quantity = oi.Quantity,
                    UnitPrice = oi.UnitPrice,
                    ProductName = oi.Product.Name
                }).ToList()
            };
        }



    }
}
