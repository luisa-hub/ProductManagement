using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ProductManagement.Models
{
    public class Product
    {
        [JsonIgnore]
        public Guid Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        [JsonIgnore]
        public DateTime CreatedAt { get; set; }
        [JsonIgnore]
        public DateTime UpdatedAt { get; set; }
        public int Stock { get; set; }


        public Product(Guid id, string name, decimal price, string description, int stock)
        {
            Id = id;
            Name = name;
            Price = price;
            Description = description;
            Stock = stock;
        }
    }
}
