using ProductManagement.Models;
using System.Text.Json.Serialization;

namespace ProductManagement.Controllers
{
    public class ProductViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int Stock { get; set; }

        public ProductViewModel(Product product)
        {
            Id = product.Id;
            Name = product.Name;
            Price = product.Price;
            Description = product.Description;
            CreatedAt = product.CreatedAt;
            UpdatedAt = product.UpdatedAt;
            Stock = product.Stock;
        }
    }
}
