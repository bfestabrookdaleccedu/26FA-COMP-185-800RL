using Microsoft.EntityFrameworkCore;
using NorthPoleClassifier.Core.Models;

namespace NorthPoleClassifier.Core.Data;

public class NorthPoleDbContext : DbContext
{
    public DbSet<Child> Children { get; set; }

    public NorthPoleDbContext(DbContextOptions<NorthPoleDbContext> options) : base(options)
    {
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
                new Childame = "Becken" },
                new Child { Name = "Ronaldo" },
                new Child { Name = "Messi" },
                new Child { Name = "Rummenigge" },
                new Child { Name = "Tony" });

        });

    }
   
}
