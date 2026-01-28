using System.ComponentModel.DataAnnotations;
namespace JournalApp.Data;

public class User
{
    [Key]
    public int Id { get; set; }
    public string PinHash { get; set; } = string.Empty;
    public string Theme { get; set; } = "Light";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
