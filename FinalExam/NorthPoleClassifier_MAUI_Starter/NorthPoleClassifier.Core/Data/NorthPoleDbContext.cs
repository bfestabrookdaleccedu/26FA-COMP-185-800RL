using Microsoft.EntityFrameworkCore;
using NorthPoleClassifier.Core.Models;

namespace NorthPoleClassifier.Core.Data;

public class NorthPoleDbContext : DbContext
{
    public DbSet<Child> Children { get; set; }

    public string DbPath { get; }

    public NorthPoleDbContext(DbContextOptions<NorthPoleDbContext> options) : base(options)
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
                new Child("Maya"),
                new Child("Tom"),
                new Child("Ben"),
                new Child("Mike" ),
                new Child("Jasmine"),
                new Child("Becken"),
                new Child("Ronaldo"),
                new Child("Messi"),
                new Child("Rummenigge"),
                new Child("Tony"));

        });

    }
   
}
