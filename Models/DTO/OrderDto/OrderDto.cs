using FRONTEND_QuickAppHero.Models.Enumerations;

namespace FRONTEND_QuickAppHero.Models.DTO
{
    public class OrderDto
    {
        public OrderDto() { }

        public OrderDto
        (
            int orderId,
            int tableNumber,
            double amount,
            Status state,
            DateTime sendAt,
            DateTime readyAt
        )
        {
            OrderId = orderId;
            TableNumber = tableNumber;
            Amount = amount;
            State = state;
            SendAt = sendAt;
            ReadyAt = readyAt;
        }

        public int OrderId { get; set; }
        public int TableNumber { get; set; }
        public double Amount { get; set; }
        public Status State { get; set; }
        public DateTime SendAt { get; set; }
        public DateTime ReadyAt { get; set; }
    }


    public class AddOrderDto
    {
        public AddOrderDto() { }


        public AddOrderDto(int tableNumber, List<int> productList)
        {
            TableNumber = tableNumber;
            ProductList = productList;
        }

        public int TableNumber { get; set; }
        public List<int> ProductList { get; set; }
    }


    public class UpOrderDto
    {
        public UpOrderDto(int tableNumber)
        {
            TableNumber = tableNumber;
        }

        public int TableNumber { get; set; }
        public List<int> ProductList { get; set; }
    }

}
