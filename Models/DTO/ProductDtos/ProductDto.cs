using FRONTEND_QuickAppHero.Models.DTO.CategoryDtos;

namespace FRONTEND_QuickAppHero.Models.DTO.ProductDtos
{
    public class ProductDto
    {
        public ProductDto()
        {
            
        }
        public ProductDto(int productID, string productName, string productDescription, double productPrice)
        {
            ProductID = productID;
            ProductName = productName;
            ProductDescription = productDescription;
            ProductPrice = productPrice;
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

        public UpProductDto(int productID, string productName, string productDescription, double productPrice, List<int> categories)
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
        public List<int> Categories { get; set; }
    }
}
