using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JournalApp.Data;

public class EntryMood
{
    [Key]
    public int Id { get; set; }
    public int EntryId { get; set; }
    public int MoodId { get; set; }
    public bool IsPrimary { get; set; }

    [ForeignKey(nameof(EntryId))]
    public virtual JournalEntry Entry { get; set; } = null!;

    [ForeignKey(nameof(MoodId))]
    public virtual Mood Mood { get; set; } = null!;
}
