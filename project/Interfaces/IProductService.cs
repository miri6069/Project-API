using project.DTOs;

namespace project.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<ProductResponseDto>> GetAllProductsAsync();
        Task<ProductResponseDto> GetProductById(int id);
        Task<ProductResponseDto> AddProduct(ProductCreateDto createDto);
        Task<bool> DeleteProductAsync(int id);
        Task<bool> UpdateProductAsync(int id, ProductUpdateDto productUpdate);
        Task<ProductResponseDto?> GetProductByName(string name);
        Task<IEnumerable<ProductResponseDto>> GetProductsBySponsor(int sponsorId);
        Task<IEnumerable<ProductResponseDto>> GetProductsByNumOfBuyers(int numOfBuyers);
        Task<IEnumerable<ProductResponseDto>> GetProductsByCategory(string categoryName);
        Task<ProductStatusDto?> GetProductStatus(int productId);
        Task<IEnumerable<ProductResponseDto>> GetSortedProductByPrice();
        Task<IEnumerable<ProductResponseDto>> GetSortedProductByNumOfBuyers();
        Task<IEnumerable<ProductWithBuyersDto>> GetAllProductsWithBuyers();
    }
}
