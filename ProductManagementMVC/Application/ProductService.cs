using ProductManagement.Models;

namespace ProductManagement.Application
{
    public class ProductService
    {
        private readonly IProductRepository _productRepository;
        public ProductService(IProductRepository productRepository) { 
            _productRepository = productRepository;
        }

        public async Task<Guid> CreateProductAsync(string name, decimal price, string description, int stock)
        {
            ValidateProductFields(name, price, stock);

            var productId = Guid.NewGuid();

            var product = new Product(productId, name, price, description, stock)
            {
                CreatedAt = DateTime.UtcNow
            };

            try
            {
                var newProductId = await _productRepository.AddAsync(product);

            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while creating the product.", ex);
            }

            return productId;
        }
        public void UpdateProduct(Guid productId, string name, decimal price, string description, int stock)
        {
            var product = GetProductById(productId);
            if (product == null)
            {
                throw new KeyNotFoundException("Product not found.");
            }

            ValidateProductFields(name, price, stock);

            product.Name = name;
            product.Price = price;
            product.Description = description;
            product.Stock = stock;
            product.UpdatedAt = DateTime.UtcNow;

            try { 
                _productRepository.UpdateAsync(product);
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while updating the product.", ex);
            }
        }
        public void DeleteProduct(Guid productId)
        {
            var product = GetProductById(productId);
            if (product == null)
            {
                throw new KeyNotFoundException("Product not found.");
            }
            try
            {
                _productRepository.DeleteAsync(product);
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while deleting the product.", ex);
            }
        }
        public Product GetProductById(Guid productId)
        {
            var product = _productRepository.GetByIdAsync(productId).Result;
            if (product == null)
            {
                throw new KeyNotFoundException("Product not found.");
            }
            return product;
        }
        public List<Product> GetAllProducts()
        {
            return _productRepository.GetAllAsync().Result;
        }

        private static void ValidateProductFields(string name, decimal price, int stock)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Product name cannot be empty.");
            if (price < 0)
                throw new ArgumentException("Product price cannot be negative.");
            if (stock < 0)
                throw new ArgumentException("Product stock cannot be negative.");
        }
    }
}
