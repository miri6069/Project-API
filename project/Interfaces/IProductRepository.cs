using project.DTOs;
using project.Models;

namespace project.Interfaces
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllProductsAsync();
        Task<Product?> GetProductByIdAsync(int id);
        Task<Product?> AddNewProduct(Product product);
        Task<bool> DeleteProduct(int id);        
        Task<bool> UpdateProduct(Product product);
        Task<Product?> GetProductByName(string name);
        Task<IEnumerable<Product>> GetProductBySponsor(int sponsorId);
        Task<IEnumerable<Product>> GetProductNumOfBuyers(int numOfBuyers);
        Task<IEnumerable<Product>> GetProductsByCategory(string categoryName);
        Task<Product?> GetProductStatus(int productId);
        Task<IEnumerable<Product>> GetSortedProductByPrice();
        Task<IEnumerable<Product>> GetSortedProductByNumOfBuyers();
        Task<IEnumerable<Product>> GetAllProductsWithBuyers();
        Task<bool> UpdateIsDrawn();
    }
}
