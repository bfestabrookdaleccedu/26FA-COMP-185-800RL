using Microsoft.EntityFrameworkCore;
using NorthPoleClassifier.Core.Models;

namespace NorthPoleClassifier.Core.Data;

public class NorthPoleDbContext : DbContext
{
    public DbSet<Child> Children => Set<Child>();

    public string DbPath { get; }

    public NorthPoleDbContext(): this(CreateDefaultOptions())
    {
    }

    public NorthPoleDbContext(DbContextOptions<NorthPoleDbContext> options) : base(options)
    {
        DbPath = GetDatabasePath();
        Database.EnsureCreated();
    }

    public static string GetDatabasePath()
    {
        return Path.Combine(AppContext.BaseDirectory, "NorthPole.db");
    }
    
    // TODO (Tier 3 - Data Storage): Add DbSet<Child> and seed at least 10 children in OnModelCreating
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

        modelBuilder.Entity<Child>(child =>
        {

            child.HasData(
                new Child { ChildId = 1, Name = "Thomas Henry" },
                new Child { ChildId = 2, Name = "Hoang Nhat Phong Le" },
                new Child { ChildId = 3, Name = "Anthony Jinotti" },
                new Child { ChildId = 4, Name = "Emerson Gibbs" },
                new Child { ChildId = 5, Name = "Estephanie Arevalo Avalos" },
                new Child { ChildId = 6, Name = "Spencer Defazio" },
                new Child { ChildId = 7, Name = "Brandon Munoz" },
                new Child { ChildId = 8, Name = "Thiago Pereira" },
                new Child { ChildId = 9, Name = "Mallory Maher" },
                new Child { ChildId = 10, Name = "Matt Spielman" },
                new Child { ChildId = 11, Name = "Jamar Saleem" },
                new Child { ChildId = 12, Name = "Van Schreck" });

        });

    }

    private static DbContextOptions<NorthPoleDbContext> CreateDefaultOptions()
    {
        return new DbContextOptionsBuilder<NorthPoleDbContext>()
        .UseSqlite($"Data Source={GetDatabasePath()}")
        .Options;
    }

    protected override void OnConfiguring(DbContextOptionsBuilder options) 
    //=> options.UseSqlite($"Data Source={DbPath}");
    {
        if(!options.IsConfigured)
        {
            options.UseSqlite($"Data Source={GetDatabasePath()}");
        }
    }
   
}
