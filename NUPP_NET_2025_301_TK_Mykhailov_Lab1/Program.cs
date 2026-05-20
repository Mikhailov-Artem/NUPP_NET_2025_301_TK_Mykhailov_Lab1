using System;
using System.Threading;
using System.Threading.Tasks;
using GameStore.Common.Models;
using GameStore.Common.Services;
using GameStore.Common.Extensions;

namespace NUPP_NET_2025_301_TK_Mykhailov_Lab1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CrudService<Game> gameService = new CrudService<Game>();

            Game game1 = new Game(
                "Call of Duty",
                59.99,
                "Shooter",
                "Activision",
                2023
            );

            Game game2 = new Game(
                "Minecraft",
                29.99,
                "Sandbox",
                "Mojang",
                2011
            );

            gameService.Create(game1);
            gameService.Create(game2);

            Console.WriteLine("=== ALL GAMES ===");

            foreach (var game in gameService.ReadAll())
            {
                game.ShowInfo();
            }

            Console.WriteLine();

            Console.WriteLine("=== DISCOUNT ===");

            game1.PrintDiscount(10);

            Console.WriteLine();

            Console.WriteLine("=== PRODUCT COUNT ===");

            Product.ShowProductCount();

            Console.WriteLine();

            Console.WriteLine("=== ORDER EVENT ===");

            Order order = new Order();

            order.OrderCreated += ShowOrderMessage;

            order.CreateOrder();

            Console.WriteLine();

            Console.WriteLine("=== MUTEX EXAMPLE ===");

            for (int i = 1; i <= 5; i++)
            {
                int threadNumber = i;

                Task.Run(() =>
                {
                    MutexExample.AccessResource(threadNumber);
                });
            }

            Thread.Sleep(7000);

            Console.WriteLine();
            Console.WriteLine("Press any key to exit...");

            Console.ReadKey();
        }

        static void ShowOrderMessage(string message)
        {
            Console.WriteLine(message);
        }
    }
}