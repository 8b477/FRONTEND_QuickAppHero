using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FRONTEND_QuickAppHero.Models.DTO.RestaurantDto
{
    public class EditRestaurantDto
    {
        public string Name { get; set; } = string.Empty;
        public int Tables_qnt { get; set; }
    }
}
