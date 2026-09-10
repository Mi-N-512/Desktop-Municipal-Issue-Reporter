using PROG7312_POE.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace PROG7312_POE.DataStructures
{
    public static class ReportIssuesFeedback
    {
        private static readonly string FilePath = "issues.json";

        public static List<ReportIssue> Issues { get; private set; } = new List<ReportIssue>();

        static ReportIssuesFeedback()
        {
            LoadFromFile();
        }

        public static void AddIssue(ReportIssue issue)
        {
            Issues.Add(issue);
            SaveToFile();
        }

        public static void SaveToFile()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(FilePath, JsonSerializer.Serialize(Issues, options));
        }

        public static void LoadFromFile()
        {
            if (File.Exists(FilePath))
            {
                string json = File.ReadAllText(FilePath);
                Issues = JsonSerializer.Deserialize<List<ReportIssue>>(json) ?? new List<ReportIssue>();
            }
        }
    }
}
