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
    
   
}
