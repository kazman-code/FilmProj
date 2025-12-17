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
                // checks if local file exists, load from storage
                if (File.Exists(localPath))
                {
                    string json = await File.ReadAllTextAsync(localPath);
                    return JsonSerializer.Deserialize<List<Film>>(json);
                }

                // Otherwise download online version
                using HttpClient client = new HttpClient();
                var jsonString = await client.GetStringAsync(url);

                // Save locally
                await File.WriteAllTextAsync(localPath, jsonString);

                return JsonSerializer.Deserialize<List<Film>>(jsonString);
            }
            catch (Exception ex)
            {
                // Avoid crashes and gives reason for why it does not work
                Console.WriteLine("Error loading movies: " + ex.Message);
                return new List<Film>();
            }
        }
    }
}
