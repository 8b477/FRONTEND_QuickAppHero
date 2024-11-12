

namespace FRONTEND_QuickAppHero.Models.DTO
{
    public class RestaurantDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int TableQuantity { get; set; }
        public int Owner_ID { get; set; }
    }

    public class AddRestaurantDto
    {
        public string Name { get; set; }
        public int Tables_qnt { get; set; }
    }

    public class EditRestaurantDto
    {
        public string Name { get; set; }
        public int Tables_qnt { get; set; }
    }

    public class EditTablesQntDto
    {
        public int Tables_qnt { get; set; }
    }

}
