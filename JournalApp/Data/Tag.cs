using System.ComponentModel.DataAnnotations;

namespace JournalApp.Data;

public class Tag
{
    [Key]
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsPrebuilt { get; set; }
}
