using System;

namespace SuSiparis.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public int Quantity { get; set; }
        public DateTime OrderDate { get; set; }

        // Navigation / display
        public string CustomerName { get; set; }
    }
}
