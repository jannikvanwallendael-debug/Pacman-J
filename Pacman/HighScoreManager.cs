using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace PacMan
{
    public static class HighScoreManager
    {
        private static readonly string FilePath =
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "PacMan",
                "highscores.json");

        public static List<HighScoreEntry> Entries { get; private set; } = Load();

        public static bool IsHighScore(int score)
        {
            return Entries.Count < 10 ||
                   score > Entries[^1].Score;
        }

        public static void Add(string name, int score)
        {
            Entries.Add(new HighScoreEntry
            {
                Name = string.IsNullOrWhiteSpace(name) ? "PLAYER" : name.Trim(),
                Score = score,
                Date = DateTime.Now
            });

            Entries = Entries
                .OrderByDescending(entry => entry.Score)
                .Take(10)
                .ToList();

            Save();
        }

        private static List<HighScoreEntry> Load()
        {
            if (!File.Exists(FilePath))
                return new List<HighScoreEntry>();

            try
            {
                string json = File.ReadAllText(FilePath);
                return JsonSerializer.Deserialize<List<HighScoreEntry>>(json)
                       ?? new List<HighScoreEntry>();
            }
            catch (IOException)
            {
                return new List<HighScoreEntry>();
            }
            catch (JsonException)
            {
                return new List<HighScoreEntry>();
            }
        }

        private static void Save()
        {
            try
            {
                string? directory = Path.GetDirectoryName(FilePath);
                if (!string.IsNullOrEmpty(directory))
                    Directory.CreateDirectory(directory);

                File.WriteAllText(FilePath, JsonSerializer.Serialize(Entries));
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
        }
    }
}
