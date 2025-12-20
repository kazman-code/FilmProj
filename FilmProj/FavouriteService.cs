using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace FilmProj
{
    public class FavouriteService

        //Each users favourite films and their viewing history in json files with their name so each person can have their own info 
    {
        private static string GetFavouritesPath()
        {
            string username = Preferences.Get("username", "default");

            return Path.Combine(
                FileSystem.Current.AppDataDirectory,
                $"favourites_{username}.json"
            );
        }

        public static async Task<List<Film>> GetFavouritesAsync()
        {
            string path = GetFavouritesPath();

            if (!File.Exists(path))
                return new List<Film>();

            string json = await File.ReadAllTextAsync(path);
            return JsonSerializer.Deserialize<List<Film>>(json)
                   ?? new List<Film>();
        }

        public static async Task AddToFavouritesAsync(Film film)
        {
            var favourites = await GetFavouritesAsync();

            // prevent duplicates
            if (favourites.Any(f => f.title == film.title && f.year == film.year))
                return;

            favourites.Add(film);

            string json = JsonSerializer.Serialize(favourites, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            await File.WriteAllTextAsync(GetFavouritesPath(), json);
        }

    }
}
