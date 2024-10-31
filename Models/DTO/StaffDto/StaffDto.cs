using FRONTEND_QuickAppHero.Models.Enumerations;

namespace FRONTEND_QuickAppHero.Models.DTO
{
    public class StaffDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Roles Role { get; set; }
        public DateTime StartDate { get; set; }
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
        public CreateStaffDto(int idRestau, string name, Roles role, DateTime date)
        {
            IdRestau = idRestau;
            Name = name;
            Role = role;
            StartDate = date;   
            
        }

        public int IdRestau { get; set; }
        public string Name { get; set; }
        public Roles Role { get; set; }
        public DateTime StartDate { get; set; }
    }
}
