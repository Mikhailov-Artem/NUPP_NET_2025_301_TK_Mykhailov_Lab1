using System;

namespace GameStore.Common.Models
{
    // inheritance
    public class Game : Product
    {
        public string Genre { get; set; }
        public string Developer { get; set; }
        public int ReleaseYear { get; set; }

        // constructor
        public Game(string name, double price, string genre, string developer, int releaseYear)
        {
            Name = name;
            Price = price;
            Genre = genre;
            Developer = developer;
            ReleaseYear = releaseYear;
        }

        // method override
        public override void ShowInfo()
        {
            Console.WriteLine($"Game: {Name}, Genre: {Genre}, Price: {Price}");
        }
    }
}
