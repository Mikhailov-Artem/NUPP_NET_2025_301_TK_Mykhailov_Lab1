using System;
using System.Linq;

namespace GameStore.Common.Models
{
    // inheritance
    public class Game : Product
    {
        public string Genre { get; set; }
        public string Developer { get; set; }
        public int ReleaseYear { get; set; }

        private static Random random = new Random();

        // constructor
        public Game(string name, double price, string genre, string developer, int releaseYear)
        {
            Name = name;
            Price = price;
            Genre = genre;
            Developer = developer;
            ReleaseYear = releaseYear;
        }

        public static Game CreateNew()
        {
            string[] names =
            {
                "Minecraft",
                "Call of Duty",
                "GTA V",
                "Cyberpunk 2077",
                "The Witcher 3"
            };

            string[] genres =
            {
                "Sandbox",
                "Shooter",
                "RPG",
                "Action"
            };

            string[] developers =
            {
                "Mojang",
                "Activision",
                "CD Projekt",
                "Rockstar Games"
            };

            return new Game(
                names[random.Next(names.Length)],
                random.Next(10, 100),
                genres[random.Next(genres.Length)],
                developers[random.Next(developers.Length)],
                random.Next(2000, 2025)
            );
        }

        // method override
        public override void ShowInfo()
        {
            Console.WriteLine($"Game: {Name}, Genre: {Genre}, Price: {Price}");
        }
    }
}