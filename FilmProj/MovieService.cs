using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace FilmProj
{
    public class MovieService
    {   //json film info link
        private readonly string localPath = Path.Combine(FileSystem.Current.AppDataDirectory, "movies.json");
        private readonly string url = "https://raw.githubusercontent.com/DonH-ITS/jsonfiles/refs/heads/main/moviesemoji.json";

        public async Task<List<Film>> GetMoviesAsync()
        {
            try
            {
                string json;

                // 1. Load JSON (local first, otherwise download)
                if (File.Exists(localPath))
                {
                    json = await File.ReadAllTextAsync(localPath);
                }
                else
                {
                    using HttpClient client = new HttpClient();
                    json = await client.GetStringAsync(url);
                    await File.WriteAllTextAsync(localPath, json);
                }

                // 2. IMPORTANT: case-insensitive JSON mapping
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                // 3. Deserialize safely
                return JsonSerializer.Deserialize<List<Film>>(json, options) ?? new List<Film>();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading movies: " + ex.Message);
                return new List<Film>();
            }
        }
    }
}
