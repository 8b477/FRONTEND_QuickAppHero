
namespace FRONTEND_QuickAppHero.Models.DTO
{
    public class ProductDto
    {
        public ProductDto()
        {
            
        }

        public ProductDto(int productID, string productName, string productDescription, double productPrice, List<CategoryDto> categories)
        {
            ProductID = productID;
            ProductName = productName;
            ProductDescription = productDescription;
            ProductPrice = productPrice;
            Categories = categories;
        }

        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public string ProductDescription { get; set; }
        public double ProductPrice { get; set; }
        public List<CategoryDto> Categories { get; set; }
    }

    public class UpProductDto
    {
        public UpProductDto() {}

        public UpProductDto(int id, string name, string description, double price, List<int> categoriesId)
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
        public List<int> CategoriesId { get; set; }
    }

    public class AddProductDto
    {
        public AddProductDto(string name, string description, double price, List<int> categoriesId, int restaurantId)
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
        public List<int> CategoriesId { get; set; }
        public int RestaurantId { get; set; }
    }
}
