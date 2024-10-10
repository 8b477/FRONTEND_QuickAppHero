namespace FRONTEND_QuickAppHero.Models.DTO.RestaurantDto
{
    public class GetAllRestaurantsDto
    {

        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Tables_qnt { get; set; }
        public int Owner_ID { get; set; }

    }
}
