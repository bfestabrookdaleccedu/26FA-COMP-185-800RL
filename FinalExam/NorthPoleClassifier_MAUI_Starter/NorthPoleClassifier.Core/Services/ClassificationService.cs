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
        
        try {

            if (npContext == null) { return; }

            Random random = new Random();

            // Stage 1 (50/50 random Naughty/Nice)
            foreach(var c in npContext.Children) // check children list from db
            {
                // if child is null return
                if (c == null) { return; }

                if (c.Status == null)
                // start all children nice
                    c.Status = true;
                if (random.NextDouble() <= 0.5)
                // make some naughty
                    c.Status = false;
            }

            // checking it twice Stage 2 (strict second-chance check for Naughty children)
            foreach (var c in npContext.Children)
            // check children list from db
            {
                // if child is null return
                if (c == null)
                    return;

                if (c.Status == false)
                {
                    // flip some
                    if (random.NextDouble() >= 0.75)
                        c.Status = true;
                }
            }
        }
        catch (Exception e) { Console.WriteLine($"Unexpected error: {e.Message}"); }
    
    }

}