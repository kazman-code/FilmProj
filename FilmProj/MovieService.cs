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

        public async Task<List<FilmProj.Film>> GetMoviesAysnc()
        {
            if (File.Exists(localPath))
            {
                string json = await File.ReadAllTextAsync(localPath);
                return JsonSerializer.Deserialize<List<FilmProj.Film>>(json);
            }

            // If info is not already svaed it will be downloaded
            using var client = new HttpClient();
            string downloadedJson = await client.GetStringAsync(url);

            // The json is saved locally so it does not have to be reinstalled every time the app is used
            await File.WriteAllTextAsync(localPath, downloadedJson);

            // The film list is returned
            return JsonSerializer.Deserialize<List<FilmProj.Film>>(downloadedJson);
        }

    }
}
