using Microsoft.EntityFrameworkCore;
using NorthPoleClassifier.Core.Models;

namespace NorthPoleClassifier.Core.Data;

public class NorthPoleDbContext : DbContext
{
    public DbSet<Child> Children { get; set; }

    public string DbPath { get; }

    public NorthPoleDbContext()
    {

        string basePath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        string folderPath = Path.Join(basePath, "COMP-185-800RL Final");
        Directory.CreateDirectory(folderPath);
        DbPath = Path.Join(folderPath, "SantaList.db");

        Database.Migrate(); // Check for Database file on current PC, create if it doesn't exist

    }
    
    // TODO (Tier 3 - Data Storage): Add DbSet<Child> and seed at least 10 children in OnModelCreating
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

        modelBuilder.Entity<Child>(child =>
        {

            child.HasData(
                new Child { ChildId = 1, Name = "Maya" },
                new Child { ChildId = 2, Name = "Tom" },
                new Child { ChildId = 3, Name = "Ben" },
                new Child { ChildId = 4, Name = "Mike" },
                new Child { ChildId = 5, Name = "Jasmine" },
                new Child { ChildId = 6, Name = "John" },
                new Child { ChildId = 7, Name = "Matt" },
                new Child { ChildId = 8, Name = "Messi" },
                new Child { ChildId = 9, Name = "Rummenigge" },
                new Child { ChildId = 10, Name = "Tony" });

        });

    }

    protected override void OnConfiguring(DbContextOptionsBuilder options) => options.UseSqlite($"Data Source={DbPath}");
   
}
