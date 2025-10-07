using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace HangmanGame.Model
{
    public static class WordBank
    {
        private static Dictionary<string, List<string>> Categories = new(StringComparer.OrdinalIgnoreCase);
        private static Random random = new();

        public static void LoadFromCSV(string filePath)
        {
            if (!File.Exists(filePath))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error: CSV file not found at {filePath}");
                Console.ResetColor();
                Environment.Exit(1);
            }

            var lines = File.ReadAllLines(filePath);
            foreach (var line in lines.Skip(1))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var parts = line.Split(',');
                if (parts.Length != 2) continue;

                var category = parts[0].Trim();
                var word = parts[1].Trim().ToUpper();

                if (!Categories.ContainsKey(category)) //if the category is already there add the word
                    Categories[category] = new List<string>();

                Categories[category].Add(word);
            }

            if (Categories.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("No words loaded from the CSV file.");
                Console.ResetColor();
                Environment.Exit(1);
            }
        }

        public static (string word, string category) GetRandomWord()
        {
            var category = Categories.Keys.ElementAt(random.Next(Categories.Count));
            var words = Categories[category];
            var word = words[random.Next(words.Count)];
            return (word, category);
        }
        public static void AddWord(string category, string word)
        {
            category = category.Trim();
            word = word.Trim();

            if (!Categories.ContainsKey(category))
                Categories[category] = new List<string>();

            Categories[category].Add(word);

            // Save to CSV
            File.AppendAllText("clues.csv", $"{category},{word}{Environment.NewLine}");
        }

        public static void DisplayAllWords()
        {
            foreach (var cat in Categories)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"\nCategory: {cat.Key}");
                Console.ResetColor();
                foreach (var w in cat.Value)
                    Console.WriteLine($"  - {w}");
            }
        }

    }
}
