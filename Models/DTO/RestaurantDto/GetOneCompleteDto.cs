using FRONTEND_QuickAppHero.Models.DTO.OrderDtos;
using FRONTEND_QuickAppHero.Models.DTO.ProductDtos;
using FRONTEND_QuickAppHero.Models.DTO.StaffDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FRONTEND_QuickAppHero.Models.DTO.RestaurantDto
{
    public class GetOneCompleteDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int TableQuantity { get; set; }
        public int Owner_ID { get; set; }
        public List<GetOrderDto>? Orders { get; set; }
        public List<GetProductDto>? Menu { get; set; }
        public List<GetStaffDto>? Staffs { get; set; }
    }
}
