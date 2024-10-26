
using System.Text.Json.Serialization;

namespace FRONTEND_QuickAppHero.Models.DTO
{
    public class ProductDto
    {
        public ProductDto()
        {
            
        }

        public ProductDto(int productID, string productName, string productDescription, double productPrice, CategoryDto category)
        {
            ProductID = productID;
            ProductName = productName;
            ProductDescription = productDescription;
            ProductPrice = productPrice;
            Category = category;
        }

        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public string ProductDescription { get; set; }
        public double ProductPrice { get; set; }

        [JsonPropertyName("categorie")]
        public CategoryDto Category { get; set; }
    }

    public class UpProductDto
    {
        public UpProductDto() {}

        public UpProductDto(int id, string name, string description, double price, int categoriesId)
        {
            Id = id;
            Name = name;
            Description = description;
            Price = price;
            CategoriesId = categoriesId;
        }

        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public double Price { get; set; }
        public int CategoriesId { get; set; }
    }

    public class AddProductDto
    {
        public AddProductDto(string name, string description, double price, int categoriesId, int restaurantId)
        {
            Name = name;
            Description = description;
            Price = price;
            CategoriesId = categoriesId;
            RestaurantId = restaurantId;
        }

        public string Name { get; set; }
        public string Description { get; set; }
        public double Price { get; set; }
        public int CategoriesId { get; set; }
        public int RestaurantId { get; set; }
    }
}
