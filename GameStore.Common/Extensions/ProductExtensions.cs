using System;
using GameStore.Common.Models;

namespace GameStore.Common.Extensions
{
    // extension method
    public static class ProductExtensions
    {
        public static void PrintDiscount(this Product product, double discount)
        {
            double newPrice = product.Price - discount;

            Console.WriteLine($"Discounted price for {product.Name}: {newPrice}");
        }
    }
}
