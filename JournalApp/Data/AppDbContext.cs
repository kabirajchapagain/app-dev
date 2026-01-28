using Microsoft.EntityFrameworkCore;
using Microsoft.Maui.Storage;
using System.IO;
using System.Linq;

namespace JournalApp.Data;

public class AppDbContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<JournalEntry> JournalEntries { get; set; }
    public DbSet<Mood> Moods { get; set; }
    public DbSet<EntryMood> EntryMoods { get; set; }
    public DbSet<Tag> Tags { get; set; }
    public DbSet<EntryTag> EntryTags { get; set; }

    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "journal.db");
            optionsBuilder.UseSqlite($"Data Source={dbPath}");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Unique constraint on JournalEntry.Date per UserId
        modelBuilder.Entity<JournalEntry>()
            .HasIndex(e => new { e.UserId, e.Date })
            .IsUnique();

        // Composite unique index on EntryMood (EntryId, MoodId)
        modelBuilder.Entity<EntryMood>()
            .HasIndex(em => new { em.EntryId, em.MoodId })
            .IsUnique();

        // Unique index on Tag.Name
        modelBuilder.Entity<Tag>()
            .HasIndex(t => t.Name)
            .IsUnique();

        // Composite unique index on EntryTag (EntryId, TagId)
        modelBuilder.Entity<EntryTag>()
            .HasIndex(et => new { et.EntryId, et.TagId })
            .IsUnique();

        // Seed Moods
        modelBuilder.Entity<Mood>().HasData(
            // Positive
            new Mood { Id = 1, Name = "Happy", Category = "Positive", Emoji = "😊" },
            new Mood { Id = 2, Name = "Excited", Category = "Positive", Emoji = "🤩" },
            new Mood { Id = 3, Name = "Relaxed", Category = "Positive", Emoji = "😌" },
            new Mood { Id = 4, Name = "Grateful", Category = "Positive", Emoji = "🙏" },
            new Mood { Id = 5, Name = "Confident", Category = "Positive", Emoji = "💪" },
            // Neutral
            new Mood { Id = 6, Name = "Calm", Category = "Neutral", Emoji = "😐" },
            new Mood { Id = 7, Name = "Thoughtful", Category = "Neutral", Emoji = "🤔" },
            new Mood { Id = 8, Name = "Curious", Category = "Neutral", Emoji = "🧐" },
            new Mood { Id = 9, Name = "Nostalgic", Category = "Neutral", Emoji = "🎭" },
            new Mood { Id = 10, Name = "Bored", Category = "Neutral", Emoji = "😑" },
            // Negative
            new Mood { Id = 11, Name = "Sad", Category = "Negative", Emoji = "😢" },
            new Mood { Id = 12, Name = "Angry", Category = "Negative", Emoji = "😠" },
            new Mood { Id = 13, Name = "Stressed", Category = "Negative", Emoji = "😰" },
            new Mood { Id = 14, Name = "Lonely", Category = "Negative", Emoji = "😔" },
            new Mood { Id = 15, Name = "Anxious", Category = "Negative", Emoji = "😟" }
        );

        // Seed Pre-built Tags
        string[] prebuiltTags = {
            "Work", "Career", "Studies", "Family", "Friends", "Relationships", "Health", "Fitness", 
            "Personal Growth", "Self-care", "Hobbies", "Travel", "Nature", "Finance", "Spirituality", 
            "Birthday", "Holiday", "Vacation", "Celebration", "Exercise", "Reading", "Writing", 
            "Cooking", "Meditation", "Yoga", "Music", "Shopping", "Parenting", "Projects", 
            "Planning", "Reflection"
        };

        var tagsToSeed = prebuiltTags.Select((name, index) => new Tag { Id = index + 1, Name = name, IsPrebuilt = true }).ToList();
        modelBuilder.Entity<Tag>().HasData(tagsToSeed);
    }
}
