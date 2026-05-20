using System;

namespace GameStore.Common.Models
{
    public class Product
    {
        // static field
        public static int ProductCount;

        public Guid Id { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }

        // static constructor
        static Product()
        {
            ProductCount = 0;
        }

        // constructor
        public Product()
        {
            Id = Guid.NewGuid();
            ProductCount++;
        }

        // method
        public virtual void ShowInfo()
        {
            Console.WriteLine($"Product: {Name}, Price: {Price}");
        }

        // static method
        public static void ShowProductCount()
        {
            Console.WriteLine($"Total products: {ProductCount}");
        }
    }
}
