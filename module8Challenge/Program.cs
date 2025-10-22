using System;
using System.Collections.Generic;
using System.Linq; 

namespace VideoGames
{
    public class Program
    {
        public static void Main(string[] args)
        {
            //create a list to store videogame objects
            List<VideoGame> games = new List<VideoGame>();

            //add at least 5 video games to the list
            games.Add(new VideoGame { Name = "Super Mario Bros.", Genre = "Platform", Rating = 4.5 });
            games.Add(new VideoGame { Name = "The Legend of Zelda", Genre = "Adventure", Rating = 4.8 });
            games.Add(new VideoGame { Name = "Call of Duty", Genre = "Shooter", Rating = 3.9 });
            games.Add(new VideoGame { Name = "Minecraft", Genre = "Sandbox", Rating = 4.7 });
            games.Add(new VideoGame { Name = "Fortnite", Genre = "Battle Royale", Rating = 4.1 });

            //LINQ query: filter only games with rating >= 4
            var topRatedGames = (from game in games
                                 where game.Rating >= 4
                                 select game).ToList();

            //LINQ query: sort filtered games alphabetically by name
            var sortedGames = (from game in topRatedGames
                               orderby game.Name
                               select game).ToList();

            //print the sorted list of top-rated games
            Console.WriteLine("Top-Rated Video Games (Rating 4 or higher):");
            foreach (var game in sortedGames)
            {
                Console.WriteLine($"- {game.Name} ({game.Genre}) - Rating: {game.Rating}");
            }

            //pause the program before closing
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
