using project.DTOs;
using project.Interfaces;
using project.Models;
using project.Repositories;

namespace project.Services
{
    public class ProductService: IProductService
    {

        private readonly IProductRepository _productRepository;
        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        public async Task<IEnumerable<ProductResponseDto>> GetAllProductsAsync()
        {
            var products = await _productRepository.GetAllProductsAsync();
            return products.Select(MapToResponseDto);
        }
        public async Task<ProductResponseDto> GetProductById(int id)
        {
            var product = await _productRepository.GetProductByIdAsync(id);
            if (product == null) return null;
            return MapToResponseDto(product);
        }
        public async Task<ProductResponseDto> AddProduct(ProductCreateDto createDto)
        {
            var newProduct = new Product
            {
                Name = createDto.Name,
                Description = createDto.Description,
                Price = createDto.Price,
                CategoryId = createDto.CategoryId,
                SponsorId = createDto.SponsorId,
                ImageUrl = createDto.ImageUrl
            };
            var addedProduct = await _productRepository.AddNewProduct(newProduct);
            return MapToResponseDto(addedProduct);
        }
        public async Task<bool> DeleteProductAsync(int id)
        {
            return await _productRepository.DeleteProduct(id);
        }
        public async Task<bool> UpdateProductAsync(int id, ProductUpdateDto productUpdate)
        {
            var existingProduct = await _productRepository.GetProductByIdAsync(id);
            if (existingProduct == null)
            {
                return false;
            }
            existingProduct.Name = productUpdate.Name ?? existingProduct.Name;
            existingProduct.Description = productUpdate.Description ?? existingProduct.Description;
            existingProduct.Price = productUpdate.Price ?? existingProduct.Price;
            existingProduct.CategoryId = productUpdate.CategoryId != 0 ? productUpdate.CategoryId : existingProduct.CategoryId;
            existingProduct.SponsorId = productUpdate.SponsorId != 0 ? productUpdate.SponsorId : existingProduct.SponsorId;
            existingProduct.ImageUrl = productUpdate.ImageUrl ?? existingProduct.ImageUrl;
            return await _productRepository.UpdateProduct(existingProduct);
        }
        public async Task<ProductResponseDto?> GetProductByName(string name)
        {
            var product = await _productRepository.GetProductByName(name);
            if (product == null) return null;
            return MapToResponseDto(product);
        }
        public async Task<IEnumerable<ProductResponseDto>> GetProductsBySponsor(int sponsorId)
        {
            var products = await _productRepository.GetProductBySponsor(sponsorId);
            return products.Select(MapToResponseDto);
        }
        public async Task<IEnumerable<ProductResponseDto>> GetProductsByNumOfBuyers(int numOfBuyers)
        {
            var products = await _productRepository.GetProductNumOfBuyers(numOfBuyers);
            return products.Select(MapToResponseDto);
        }
        public async Task<IEnumerable<ProductResponseDto>> GetProductsByCategory(string categoryName)
        {
            var products = await _productRepository.GetProductsByCategory(categoryName);
            return products.Select(MapToResponseDto);
        }
        public async Task<ProductStatusDto?> GetProductStatus(int productId)
        {
            var status = await _productRepository.GetProductStatus(productId);
            if(status == null) return null;
            var orders = status.OrderItems.Where(oi => oi.Order != null && oi.Order.IsComplete);
            return new ProductStatusDto
            {
                ProductId = status.Id,
                ProductName =  status.Name,
                NumOfBuyers = orders.Sum(oi=>oi.Quantity),
                TotalRevenue = orders.Sum(oi => oi.Quantity * oi.UnitPrice)
            };

        }
        public async Task<IEnumerable<ProductResponseDto>> GetSortedProductByPrice()
        {
            var products = await _productRepository.GetSortedProductByPrice();
            return products.Select(MapToResponseDto);
        }
        public async Task<IEnumerable<ProductResponseDto>> GetSortedProductByNumOfBuyers()
        {
            var products = await _productRepository.GetSortedProductByNumOfBuyers();
            return products.Select(MapToResponseDto);
        }


        private static ProductResponseDto MapToResponseDto(Product product)
        {
            return new ProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = (decimal)product.Price,
                NumOfBuyers = product.NumOfBuyers,
                CategoryId = product.CategoryId,
                CategoryName = product.Category !=null ? product.Category.Name : string.Empty,
                SponsorId= product.SponsorId,
                SponsorName=product.Sponsor != null ? product.Sponsor.FullName : string.Empty,
                ImageUrl = product.ImageUrl

            };
        }
        public async Task<IEnumerable<ProductWithBuyersDto>> GetAllProductsWithBuyers()
        {
            var products = await _productRepository.GetAllProductsWithBuyers();
            return products.Select(product => new ProductWithBuyersDto
            {
                Id = product.Id,
                Name = product.Name,
                TotalRevenue = product.OrderItems
                                    .Where(oi => oi.Order.IsComplete)
                                    .Sum(oi => oi.Quantity * oi.UnitPrice),
                Buyers = product.OrderItems
                .Where(oi=>oi.Order.IsComplete)
                .Select(oi=>oi.Order.User)
                .Distinct()
               .Select(u=> MapToResponseUserDto(u,product.Id))
               .ToList()

            });
        }
        private static UserResponseToProductDto MapToResponseUserDto(User? user, int productId)
        {
            return new UserResponseToProductDto

            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Phone = user.PhoneNumber,
                Quntity = user.Orders.SelectMany(i => i.OrderItems)
                                .Where(oi => oi.ProductId == productId)
                                        .Sum(oi => oi.Quantity)

            };
        }
      

    }
}
