using PROG7312_POE.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace PROG7312_POE.DataStructures
{
    public static class StoreFeedback
    {
        private static readonly string FilePath = "feedback.json";

        public static List<Feedback> Feedbacks { get; private set; } = new List<Feedback>();

        static StoreFeedback()
        {
            LoadFromFile();
        }

        public static void AddFeedback(Feedback feedback)
        {
            Feedbacks.Add(feedback);
            SaveToFile();
        }

        public static void SaveToFile()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(FilePath, JsonSerializer.Serialize(Feedbacks, options));
        }

        public static void LoadFromFile()
        {
            if (File.Exists(FilePath))
            {
                string json = File.ReadAllText(FilePath);
                Feedbacks = JsonSerializer.Deserialize<List<Feedback>>(json) ?? new List<Feedback>();
            }
        }
    }
}
