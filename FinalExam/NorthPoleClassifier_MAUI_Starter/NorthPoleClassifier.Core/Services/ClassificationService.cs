using NorthPoleClassifier.Core.Models;
using NorthPoleClassifier.Core.Data;

namespace NorthPoleClassifier.Core.Services;

public class ClassificationService
{
    // TODO: Implement Stage 1 (50/50 random Naughty/Nice) and
    // Stage 2 (strict second-chance check for Naughty children)

    // TODO: Add error handling (e.g., null checks or try/catch)

    public static void CheckListTwice()
    {
        using var npContext = new NorthPoleDbContext();

        try
        {
            Random random = new Random();

            foreach (var child in npContext.Children)
            {
                child.Status = random.NextDouble() <= 0.5 ? false : true;
                child.WasReclassified = false;
            }

            foreach (var child in npContext.Children)
            {
                if (child.Status == false && random.NextDouble() >= 0.75)
                {
                    child.Status = true;
                    child.WasReclassified = true;
                }
            }

            npContext.SaveChanges();
        }
        catch (Exception exception)
        {
            Console.WriteLine($"Unexpected error: {exception.Message}");
        }
    }

}