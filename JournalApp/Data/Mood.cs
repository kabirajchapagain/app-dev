using System.ComponentModel.DataAnnotations;

namespace JournalApp.Data;

public class Mood
{
    [Key]
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty; // Positive, Neutral, Negative
    public string Emoji { get; set; } = string.Empty;
}
