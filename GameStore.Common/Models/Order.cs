using System;

namespace GameStore.Common.Models
{
    public class Order
    {
        public Guid Id { get; set; }
        public string OrderNumber { get; set; }
        public double TotalPrice { get; set; }
        public DateTime OrderDate { get; set; }

        // delegate
        public delegate void OrderCreatedHandler(string message);

        // event
        public event OrderCreatedHandler OrderCreated;

        public Order()
        {
            Id = Guid.NewGuid();
        }

        public void CreateOrder()
        {
            OrderCreated?.Invoke("Order was successfully created!");
        }
    }
}
