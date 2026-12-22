using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NorthPoleClassifier.Core.Data;
using NorthPoleClassifier.Core.Services;

namespace NorthPoleClassifier.Maui;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        // TODO: Register ClassificationService (e.g., builder.Services.AddSingleton<ClassificationService>();)
            builder.Services.AddSingleton<ClassificationService>();
        // TODO (Tier 3 - Data Storage): Register NorthPoleDbContext with SQLite
        // string dbPath = Path.Combine(FileSystem.AppDataDirectory, "northpole.db");
        string dbPath = Path.Combine(FileSystem.AppDataDirectory, "northpole.db");
        // builder.Services.AddDbContext<NorthPoleDbContext>(options => options.UseSqlite($"Data Source={dbPath}"));
         builder.Services.AddDbContext<NorthPoleDbContext>(options => options.UseSqlite($"Data Source={dbPath}"));
        public class NorthPoleDbContext: DbContext{
            public DbSet<Child> Children => Set<Child>();
            public string DbPath{get;}
            public NorthPoleDbContext(){
                 var folder = Environment.SpecialFolder.ApplicationData;
                 var path = Environment.GetFolderPath(folder);
                 DbPath = System.IO.Path.Join(path, "northpole.db");
            }
            protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
              => optionsBuilder.UseSqlite($"Data Source={DbPath}");
        }
        

        builder.Services.AddTransient<MainPage>();

        // Adds the DB context
        builder.Services.AddDbContext<NorthPoleDbContext>(options => options.UseSqlite($"Data Source={Path.Combine(FileSystem.AppDataDirectory, "NorthPole.db")}"));

        var app = builder.Build();

        // TODO (Tier 3 - Data Storage): Ensure SQLite database is created on startup
        // Creates a temporary scope and ensures the database exists
        using (IServiceScope scope = app.Services.CreateScope())
        {
            NorthPoleDbContext db = scope.ServiceProvider.GetRequiredService<NorthPoleDbContext>();
            db.Database.EnsureDeleted();
            db.Database.EnsureCreated();
        }

        return app;
    }
}
