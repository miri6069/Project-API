using Microsoft.EntityFrameworkCore;
using project.Data;
using project.DTOs;
using project.Interfaces;
using project.Models;
using System.ComponentModel;
namespace project.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext _context;
        public ProductRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Sponsor)
                .ToListAsync();
        }
        public async Task<Product?> GetProductByIdAsync(int id)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Sponsor)
                .FirstOrDefaultAsync(p => p.Id == id);
        }
        public async Task<Product?> AddNewProduct(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return product;
        }
        public async Task<bool> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return false;
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> UpdateProduct(Product product)
        {
            var existingProduct = await _context.Products.FindAsync(product.Id);
            if (existingProduct == null)
                return false;
            existingProduct.Name = product.Name;
            existingProduct.Description = product.Description;
            existingProduct.Price = product.Price;
            existingProduct.CategoryId = product.CategoryId;
            existingProduct.SponsorId = product.SponsorId;
            existingProduct.NumOfBuyers = product.NumOfBuyers;
            existingProduct.ImageUrl = product.ImageUrl;

            await _context.SaveChangesAsync();
            return true;

        }
        public async Task<Product?> GetProductByName(string name)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Sponsor)
                .FirstOrDefaultAsync(p => p.Name == name);
        }
        public async Task<IEnumerable<Product>> GetProductBySponsor(int sponsorId)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Sponsor)
                .Where(p => p.SponsorId == sponsorId)
                .ToListAsync();
        }
        public async Task<IEnumerable<Product>> GetProductNumOfBuyers(int numOfBuyers)
        {
            return await _context.Products
                       .Include(p => p.Category)
                       .Include(p => p.Sponsor)
                       .Where(p => p.NumOfBuyers == numOfBuyers)
                       .ToListAsync();
        }
        //public async Task<IEnumerable<Product>> GetProductsByCategory(string categoryName)
        //{
        //    return await _context.Products
        //        .Include(p => p.Category)
        //        .Include(p => p.Sponsor)
        //        .Where(p => p.Name == categoryName)
        //        .ToListAsync();
        //}
        public async Task<IEnumerable<Product>> GetProductsByCategory(string categoryName)
        {
            var cleanName = categoryName.Trim();

            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Sponsor)
                // חיפוש בתוך השם של הקטגוריה המקושרת
                .Where(p => p.Category.Name.Contains(cleanName))
                .ToListAsync();
        }
        public async Task<Product?> GetProductStatus(int productId)
        { 
            return await _context.Products
                .Include(p => p.OrderItems)
                    .ThenInclude(oi => oi.Order)
                .FirstOrDefaultAsync(p => p.Id == productId);
        }

        public async Task<IEnumerable<Product>> GetSortedProductByPrice()
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Sponsor)
                .OrderByDescending(p => p.Price)
                .ToListAsync();
        }
        public async Task<IEnumerable<Product>> GetSortedProductByNumOfBuyers()
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Sponsor)
                .OrderByDescending(p => p.NumOfBuyers)
                .ToListAsync();
        }
        public async Task<IEnumerable<Product>> GetAllProductsWithBuyers()
        {
            return await _context.Products
                .Include(p=>p.OrderItems)
                .ThenInclude(oi=>oi.Order)
                .ThenInclude(u=>u.User)
                .ToListAsync();

        }
        public async Task<bool>  UpdateIsDrawn()
        {
            var productsToUpdate = await _context.Products
                .ToListAsync();
            if (productsToUpdate.Count == 0)
            {
                return false; // No products to update
            }
            foreach (var product in productsToUpdate)
            {
                product.IsDrawn = false;
            }
            await _context.SaveChangesAsync();
            return true; // Products were updated
        }

    }
}
