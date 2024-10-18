using FRONTEND_QuickAppHero.Models.Enumerations;

namespace FRONTEND_QuickAppHero.Models.DTO
{
    public class OrderDto
    {
        public int OrderId { get; set; }
        public int TableNumber { get; set; }
        public double Amount { get; set; }
        public Status State { get; set; }
        public DateTime SendAt { get; set; }
        public DateTime ReadyAt { get; set; }
    }
}
