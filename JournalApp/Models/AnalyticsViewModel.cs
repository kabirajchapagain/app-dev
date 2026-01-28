using System;
using System.Collections.Generic;

namespace JournalApp.Models;

public class AnalyticsViewModel
{
    public Dictionary<string, int> MoodDistribution { get; set; } = new();
    public Dictionary<string, double> MoodDistributionPercent { get; set; } = new();
    public string MostFrequentMood { get; set; } = "None";
    public string MostFrequentMoodEmoji { get; set; } = "❓";
    public Dictionary<string, int> TopTags { get; set; } = new();
    public Dictionary<string, double> TagBreakdown { get; set; } = new();
    public List<WordCountTrend> WordCountTrends { get; set; } = new();
    public int TotalEntries { get; set; }
    public double AverageWordCount { get; set; }
}

public class WordCountTrend
{
    public DateTime Date { get; set; }
    public int WordCount { get; set; }
}
