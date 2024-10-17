using FRONTEND_QuickAppHero.Models.Enumerations;

namespace FRONTEND_QuickAppHero.Models.DTO.StaffDtos
{
    public class GetStaffDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Roles Role { get; set; }
    }

    public class UpdateStaffDto
    {
        public UpdateStaffDto(string name, Roles role, int restaurantId)
        {
            Name = name;
            Role = role;
            RestaurantId = restaurantId;
        }
        public string Name { get; set; } 
        public Roles Role { get; set; }
        public int RestaurantId { get; set; }
    }

    public class CreateStaffDto
    {
        public CreateStaffDto(int idRestau, string name, Roles role)
        {
            IdRestau = idRestau;
            Name = name;
            Role = role;
        }

        public int IdRestau { get; set; }
        public string Name { get; set; }
        public Roles Role { get; set; }
    }
}
