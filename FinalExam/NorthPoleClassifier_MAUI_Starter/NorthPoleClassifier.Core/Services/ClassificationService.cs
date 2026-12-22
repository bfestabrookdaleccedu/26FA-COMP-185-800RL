using NorthPoleClassifier.Core.Models;
using NorthPoleClassifier.Core.Data;

namespace NorthPoleClassifier.Core.Services;

public class ClassificationService
{
    public static bool TryCheckListTwice(out string? errorMessage)
    {
        try
        {
            using var context = new NorthPoleDbContext();
            return TryCheckListTwice(context, null, null, out errorMessage);
        }
        catch (Exception exception)
        {
            errorMessage = $"Unable to classify the children: {exception.Message}";
            return false;
        }
    }

    public static bool TryCheckListTwice(
        NorthPoleDbContext context,
        Func<double>? stageOneRoll,
        Func<double>? stageTwoRoll,
        out string? errorMessage)
    {
        try
        {
            var firstRoll = stageOneRoll ?? new Random().NextDouble;
            var secondRoll = stageTwoRoll ?? new Random().NextDouble;

            foreach (var child in context.Children.ToList())
            {
                child.Status = firstRoll() <= 0.5 ? false : true;
                child.WasReclassified = false;
            }

            foreach (var child in context.Children.ToList())
            {
                if (child.Status == false && secondRoll() >= 0.75)
                {
                    child.Status = true;
                    child.WasReclassified = true;
                }
            }

            context.SaveChanges();
            errorMessage = null;
            return true;
        }
        catch (Exception exception)
        {
            errorMessage = $"Unable to classify the children: {exception.Message}";
            return false;
        }
    }
}