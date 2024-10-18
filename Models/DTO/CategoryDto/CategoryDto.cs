
namespace FRONTEND_QuickAppHero.Models.DTO
{
    public class CategoryDto
    {
        public CategoryDto()
        {
            
        }
        public CategoryDto(int idCategory, string categoryName)
        {
            IdCategory = idCategory;
            CategoryName = categoryName;
        }

        public int IdCategory { get; set; }
        public string CategoryName { get; set; }
    }
}
