using ProductManagement.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductManagement.Infra.Data.Features.Products
{
    public class ProductRepository : IProductRepository
    {
        private readonly ProductContext _context;
        public ProductRepository(ProductContext context) { 
            _context = context;
        }

        public async Task<Product> AddAsync(Product product)
        {
            var addedProduct = await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
            return addedProduct.Entity;
        }
        public Task UpdateAsync(Product product)
        {
             _context.Products.Update(product);
            return _context.SaveChangesAsync();
        }

        public Task DeleteAsync(Product product)
        {
            _context.Products.Remove(product);
            return _context.SaveChangesAsync();
        }
        public async Task<Product?> GetByIdAsync(Guid productId)
        {
            var product = await _context.Products.FindAsync(productId);
            return product;
        }
        public async Task<List<Product>> GetAllAsync()
        {
            var products = _context.Products.ToList();
            return products;
        }

    }
}
