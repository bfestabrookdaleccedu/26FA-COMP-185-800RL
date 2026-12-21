using Microsoft.EntityFrameworkCore;
using NorthPoleClassifier.Core.Models;

namespace NorthPoleClassifier.Core.Data;

public class NorthPoleDbContext : DbContext
{
    public NorthPoleDbContext(DbContextOptions<NorthPoleDbContext> options)
        : base(options)
    {
    }

    // TODO (Tier 3 - Data Storage): Add DbSet<Child> and seed at least 10 children in OnModelCreating
}
