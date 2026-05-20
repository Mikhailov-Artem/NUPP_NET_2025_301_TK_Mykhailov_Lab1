using System;

namespace GameStore.Common.Models
{
    // inheritance
    public class ConsoleProduct : Product
    {
        public string Brand { get; set; }
        public int Storage { get; set; }
        public bool Wireless { get; set; }

        public ConsoleProduct(string name, double price, string brand, int storage, bool wireless)
        {
            Name = name;
            Price = price;
            Brand = brand;
            Storage = storage;
            Wireless = wireless;
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"Console: {Name}, Brand: {Brand}, Price: {Price}");
        }
    }
}
