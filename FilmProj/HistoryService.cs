using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace FilmProj
{
    public static class HistoryService
    {
        private static string GetHistoryPath()
        {
            string username = Preferences.Get("username", "default");
            return Path.Combine(
                FileSystem.Current.AppDataDirectory,
                $"history_{username}.json"
            );
        }

        public static async Task<List<HistoryData>> GetHistoryAsync()
        {
            string path = GetHistoryPath();

            if (!File.Exists(path))
                return new List<HistoryData>();

            string json = await File.ReadAllTextAsync(path);
            return JsonSerializer.Deserialize<List<HistoryData>>(json)
                   ?? new List<HistoryData>();
        }

        public static async Task AddToHistoryAsync(Film film)
        {
            var history = await GetHistoryAsync();

            history.Insert(0, new HistoryData
            {
                title = film.title,
                year = film.year,
                emoji = film.emoji,
                genre = film.genre,
                viewedAt = DateTime.Now
            });

            string json = JsonSerializer.Serialize(history, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            await File.WriteAllTextAsync(GetHistoryPath(), json);
        }
    }

}
