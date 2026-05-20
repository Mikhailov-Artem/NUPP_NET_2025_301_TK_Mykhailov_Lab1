using System;

namespace GameStore.Common.Models
{
    public class Customer
    {
        public Guid Id { get; set; }
        public string FullName { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }

        public Customer()
        {
            Id = Guid.NewGuid();
        }

        public void ShowCustomer()
        {
            Console.WriteLine($"Customer: {FullName}, Age: {Age}");
        }
    }
}
