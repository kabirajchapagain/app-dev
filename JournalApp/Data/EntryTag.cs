using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JournalApp.Data;

public class EntryTag
{
    [Key]
    public int Id { get; set; }
    public int EntryId { get; set; }
    public int TagId { get; set; }

    [ForeignKey(nameof(EntryId))]
    public virtual JournalEntry Entry { get; set; } = null!;

    [ForeignKey(nameof(TagId))]
    public virtual Tag Tag { get; set; } = null!;
}
