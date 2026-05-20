using System;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using System.Threading.Tasks;
using GameStore.Common.Models;
using GameStore.Common.Services;

namespace NUPP_NET_2025_301_TK_Mykhailov_Lab1
{
    internal class Program
    {
        private static readonly object locker = new object();

        static async Task Main(string[] args)
        {
            CrudServiceAsync<Game> gameService = new CrudServiceAsync<Game>();

            Console.WriteLine("Generating games...");

            Parallel.For(0, 1000, async i =>
            {
                Game game = Game.CreateNew();

                lock (locker)
                {
                    Console.WriteLine($"Created: {game.Name}");
                }

                await gameService.CreateAsync(game);
            });

            await Task.Delay(2000);

            var games = await gameService.ReadAllAsync();

            Console.WriteLine();
            Console.WriteLine("=== STATISTICS ===");

            Console.WriteLine($"Total games: {games.Count()}");

            Console.WriteLine($"Min price: {games.Min(g => g.Price)}");

            Console.WriteLine($"Max price: {games.Max(g => g.Price)}");

            Console.WriteLine($"Average price: {games.Average(g => g.Price):F2}");

            Console.WriteLine();

            Console.WriteLine("=== PAGINATION ===");

            var firstPage = await gameService.ReadAllAsync(1, 5);

            foreach (var game in firstPage)
            {
                game.ShowInfo();
            }

            Console.WriteLine();

            Console.WriteLine("Saving to file...");

            await gameService.SaveAsync();

            Console.WriteLine("Saved successfully!");

            Console.WriteLine();

            Console.WriteLine("=== Semaphore Example ===");

            Semaphore semaphore = new Semaphore(2, 2);

            for (int i = 1; i <= 5; i++)
            {
                int taskNumber = i;

                Task.Run(() =>
                {
                    semaphore.WaitOne();

                    Console.WriteLine($"Thread {taskNumber} entered");

                    Thread.Sleep(1000);

                    Console.WriteLine($"Thread {taskNumber} exited");

                    semaphore.Release();
                });
            }

            Console.WriteLine();
            Console.WriteLine("Press any key to exit...");

            Console.ReadKey();
        }
    }
}