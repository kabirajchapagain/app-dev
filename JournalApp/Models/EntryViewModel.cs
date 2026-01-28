using System.ComponentModel.DataAnnotations;

namespace JournalApp.Models;

public class EntryViewModel
{
    public int Id { get; set; }
    
    [Required]
    public DateTime? Date { get; set; } = DateTime.Today;
    
    [Required]
    public string Title { get; set; } = string.Empty;
    
    public string Content { get; set; } = string.Empty;
    
    [Required]
    public int? PrimaryMoodId { get; set; }
    
    public List<int> SecondaryMoodIds { get; set; } = new();
    
    public List<int> TagIds { get; set; } = new();
}
