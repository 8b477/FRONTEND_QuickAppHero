using FRONTEND_QuickAppHero.Models.Enumerations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FRONTEND_QuickAppHero.Models.DTO.OrderDtos
{
    public class GetOrderDto
    {
        public int OrderId { get; set; }
        public int TableNumber { get; set; }
        public double Amount { get; set; }
        public Status State { get; set; }
        public DateTime SendAt { get; set; }
        public DateTime ReadyAt { get; set; }
    }
}
