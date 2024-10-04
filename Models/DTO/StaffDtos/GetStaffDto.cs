using FRONTEND_QuickAppHero.Models.Enumerations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FRONTEND_QuickAppHero.Models.DTO.StaffDtos
{
    public class GetStaffDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public Roles Role { get; set; }
    }
}
