using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace FilmProj
{
    public class FavouriteService
    {
        private static readonly string favPath =
            Path.Combine(FileSystem.Current.AppDataDirectory, "favourites.json");

        //json
        public static async Task<List<Film>> GetFavouritesAsync()
        {
            if (!File.Exists(favPath))
                return new List<Film>();

            string json = await File.ReadAllTextAsync(favPath);
            return JsonSerializer.Deserialize<List<Film>>(json) ?? new List<Film>();
        }

        public static async Task AddToFavouritesAsync(Film film)
        {
            var favourites = await GetFavouritesAsync();

            // Doesent allow there to be duplicates which stops crashes
            if (favourites.Any(f => f.title == film.title && f.year == film.year))
                return;

            favourites.Add(film);

            string json = JsonSerializer.Serialize(favourites, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            await File.WriteAllTextAsync(favPath, json);
        }
    }
}
