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

        builder.Services.AddSingleton<ClassificationService>();
        string dbPath = NorthPoleDbContext.GetDatabasePath();
        builder.Services.AddDbContext<NorthPoleDbContext>(options => options.UseSqlite($"Data Source={dbPath}"));
        builder.Services.AddTransient<MainPage>();

        var app = builder.Build();

        using (IServiceScope scope = app.Services.CreateScope())
        {
            NorthPoleDbContext db = scope.ServiceProvider.GetRequiredService<NorthPoleDbContext>();
            db.Database.EnsureCreated();
        }

        return app;
    }
}
