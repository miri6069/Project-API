using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer.Query.Internal;
using project.Data;
using project.Interfaces;
using project.Models;

namespace project.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly ApplicationDbContext _context;
        public OrderRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        //public async Task<IEnumerable<User?>> GetUsersByProduct(int productId)
        //{
        //    return await _context.Orders
        //         .Where(o => o.OrderItems.Any(item => item.ProductId == productId))
        //         .Where(x => x.IsComplete)
        //         .Select(o => o.User)
        //         .Distinct()
        //         .ToListAsync();
        //}

        public async Task<Order> AddItemToOrder(int orderId, int productId,int quantity)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == orderId);
            if (order == null)
            {
                throw new Exception("Order not found");
            }
            var product = order.OrderItems.FirstOrDefault(oi => oi.ProductId == productId);
            if (product != null)
            {
                product.Quantity += quantity;
            }
            else
            {
                var productItem = await _context.Products.FindAsync(productId);
                if (productItem == null)
                {
                    throw new Exception("Product not found");
                }
                
                var item = new OrderItem
                {
                    OrderId = orderId,
                    ProductId = productId,
                    Quantity = quantity,
                    UnitPrice = (decimal)productItem.Price
                };
                productItem.NumOfBuyers += quantity;
                order.OrderItems.Add(item);
            }    
            await _context.SaveChangesAsync();
            return order;
        }
        public async Task<Order> GetOrderByUserId(int userId)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.UserId == userId && !o.IsComplete);
            if (order == null)
            {
                throw new Exception("Order not found");
            }
            return order;
        }
        public async Task<bool> CompleteOrder(int orderId)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order == null)
            {
                return false;
            }
            order.IsComplete = true;
            var productIds = order.OrderItems.Select(i => i.ProductId).ToList();

            var products = await _context.Products
                .Where(p => productIds.Contains(p.Id))
                .ToListAsync();
            foreach (var item in order.OrderItems)
            {
                var product = products.FirstOrDefault(p => p.Id == item.ProductId);
                if (product != null)
                {
                    product.NumOfBuyers += item.Quantity;
                }
            }
            var newOrder = new Order
            {
                IsComplete = false,
                TotalAmount = 0,
                UserId = order.UserId,
                OrderItems = new List<OrderItem>()
            };
            _context.Orders.Add(newOrder);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<Order> RemoveItemFromOrder(int orderId, int productId)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == orderId);
            if (order == null)
            {
                throw new Exception("Order not found");
            }
            var orderItem = order.OrderItems.FirstOrDefault(oi => oi.ProductId == productId);
            if (orderItem == null)
            {
                throw new Exception("Order item not found");
            }
            order.OrderItems.Remove(orderItem);
            await _context.SaveChangesAsync();
            return order;
        }
        public async Task<Order> IncreaseItemQuantity(int orderID, int productId)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == orderID);
            if (order == null)
            {
                throw new Exception("Order not found");
            }
            var orderItem = order.OrderItems.FirstOrDefault(oi => oi.ProductId == productId);
            if (orderItem == null)
            {
                throw new Exception("Order item not found");
            }
            orderItem.Quantity += 1;
            await _context.SaveChangesAsync();
            return order;
        }
        public async Task<Order> DecreaseItemQuantity(int orderID, int productId)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == orderID);
            if (order == null)
            {
                throw new Exception("Order not found");
            }
            var orderItem = order.OrderItems.FirstOrDefault(oi => oi.ProductId == productId);
            if (orderItem == null)
            {
                throw new Exception("Order item not found");
            }
            if (orderItem.Quantity > 1)
            {
                orderItem.Quantity -= 1;
            }
            else
            {
                order.OrderItems.Remove(orderItem);
            }
            await _context.SaveChangesAsync();
            return order;
        }

    }
}
