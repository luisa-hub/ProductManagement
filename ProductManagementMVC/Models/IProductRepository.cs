namespace ProductManagement.Models
{
    public interface IProductRepository
    {
        Task<Product> AddAsync(Product product);
        Task UpdateAsync(Product product);
        Task DeleteAsync(Product product);
        Task<Product?> GetByIdAsync(Guid productId);
        Task<List<Product>> GetAllAsync();
    }
}
