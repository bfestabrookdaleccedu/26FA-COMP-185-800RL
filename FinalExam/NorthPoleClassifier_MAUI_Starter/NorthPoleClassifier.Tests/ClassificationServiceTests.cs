using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NorthPoleClassifier.Core.Data;
using NorthPoleClassifier.Core.Services;

namespace NorthPoleClassifier.Tests;

[TestClass]
public class ClassificationServiceTests
{
    [TestMethod]
    public void TryCheckListTwice_AllStageOneNaughtyAndSecondRollHigh_ReclassifiesAllChildren()
    {
        using NorthPoleDbContext context = CreateContext();

        bool succeeded = ClassificationService.TryCheckListTwice(
            context,
            () => 0.25,
            () => 0.75,
            out string? errorMessage);

        Assert.IsTrue(succeeded, errorMessage);
        Assert.AreEqual(12, context.Children.Count(child => child.Status == true));
        Assert.AreEqual(12, context.Children.Count(child => child.WasReclassified));
    }

    [TestMethod]
    public void TryCheckListTwice_StageOneNice_DoesNotReclassifyAnyChild()
    {
        using NorthPoleDbContext context = CreateContext();

        bool succeeded = ClassificationService.TryCheckListTwice(
            context,
            () => 1.0,
            () => 0.0,
            out string? errorMessage);

        Assert.IsTrue(succeeded, errorMessage);
        Assert.AreEqual(12, context.Children.Count(child => child.Status == true));
        Assert.AreEqual(0, context.Children.Count(child => child.WasReclassified));
    }

    [TestMethod]
    public void TryCheckListTwice_StageTwoBelowThreshold_KeepsChildrenNaughty()
    {
        using NorthPoleDbContext context = CreateContext();

        bool succeeded = ClassificationService.TryCheckListTwice(
            context,
            () => 0.25,
            () => 0.74,
            out string? errorMessage);

        Assert.IsTrue(succeeded, errorMessage);
        Assert.AreEqual(12, context.Children.Count(child => child.Status == false));
        Assert.AreEqual(0, context.Children.Count(child => child.WasReclassified));
    }

    [TestMethod]
    public void TryCheckListTwice_ClassificationResults_ArePersisted()
    {
        string databasePath = Path.Combine(Path.GetTempPath(), $"NorthPole-{Guid.NewGuid():N}.db");
        var options = new DbContextOptionsBuilder<NorthPoleDbContext>()
            .UseSqlite($"Data Source={databasePath}")
            .Options;

        try
        {
            using (var context = new NorthPoleDbContext(options))
            {
                bool succeeded = ClassificationService.TryCheckListTwice(
                    context,
                    () => 1.0,
                    () => 0.0,
                    out string? errorMessage);

                Assert.IsTrue(succeeded, errorMessage);
            }

            using (var verificationContext = new NorthPoleDbContext(options))
            {
                Assert.AreEqual(12, verificationContext.Children.Count(child => child.Status == true));
            }
        }
        finally
        {
            SqliteConnection.ClearAllPools();

            foreach (string path in new[]
            {
                databasePath,
                databasePath + "-shm",
                databasePath + "-wal"
            })
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
        }
    }

    [TestMethod]
    public void TryCheckListTwice_DefaultEntryPoint_CreatesDatabaseAndSavesResults()
    {
        string databasePath = NorthPoleDbContext.GetDatabasePath();
        if (File.Exists(databasePath))
        {
            Assert.Inconclusive("The default test database already exists; it was not modified.");
        }

        try
        {
            bool succeeded = ClassificationService.TryCheckListTwice(out string? errorMessage);

            Assert.IsTrue(succeeded, errorMessage);
            var options = new DbContextOptionsBuilder<NorthPoleDbContext>()
                .UseSqlite($"Data Source={databasePath}")
                .Options;
            using var verificationContext = new NorthPoleDbContext(options);
            Assert.AreEqual(12, verificationContext.Children.Count(child => child.Status.HasValue));
        }
        finally
        {
            SqliteConnection.ClearAllPools();
            foreach (string path in new[] { databasePath, databasePath + "-shm", databasePath + "-wal" })
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
        }
    }

    [TestMethod]
    public void TryCheckListTwice_DisposedContext_ReturnsErrorWithoutThrowing()
    {
        NorthPoleDbContext context = CreateContext();
        context.Dispose();

        bool succeeded = ClassificationService.TryCheckListTwice(
            context,
            () => 1.0,
            () => 0.0,
            out string? errorMessage);

        Assert.IsFalse(succeeded);
        Assert.IsTrue(errorMessage?.StartsWith("Unable to classify the children:", StringComparison.Ordinal));
    }

    [TestMethod]
    public void TryCheckListTwice_MixedFirstRolls_OnlyChecksNaughtyChildrenAgain()
    {
        using NorthPoleDbContext context = CreateContext();
        int firstRollCount = 0;
        int secondRollCount = 0;

        bool succeeded = ClassificationService.TryCheckListTwice(
            context,
            () => ++firstRollCount % 2 == 1 ? 0.5 : 0.51,
            () =>
            {
                secondRollCount++;
                return 0.74;
            },
            out string? errorMessage);

        Assert.IsTrue(succeeded, errorMessage);
        Assert.AreEqual(12, firstRollCount);
        Assert.AreEqual(6, secondRollCount);
        Assert.AreEqual(6, context.Children.Count(child => child.Status == false));
        Assert.AreEqual(6, context.Children.Count(child => child.Status == true));
        Assert.AreEqual(0, context.Children.Count(child => child.WasReclassified));
    }

    [TestMethod]
    public void TryCheckListTwice_NullRollDelegates_UsesRandomClassification()
    {
        using NorthPoleDbContext context = CreateContext();

        bool succeeded = ClassificationService.TryCheckListTwice(
            context,
            null,
            null,
            out string? errorMessage);

        Assert.IsTrue(succeeded, errorMessage);
        Assert.AreEqual(12, context.Children.Count(child => child.Status.HasValue));
        Assert.IsTrue(context.Children.All(child => !child.WasReclassified || child.Status == true));
    }

    [TestMethod]
    public void TryCheckListTwice_EmptyChildList_SucceedsWithoutRolling()
    {
        using NorthPoleDbContext context = CreateContext();
        context.Children.ExecuteDelete();

        bool succeeded = ClassificationService.TryCheckListTwice(
            context,
            () => throw new AssertFailedException("No first-stage roll should be needed."),
            () => throw new AssertFailedException("No second-stage roll should be needed."),
            out string? errorMessage);

        Assert.IsTrue(succeeded, errorMessage);
        Assert.AreEqual(0, context.Children.Count());
    }

    [TestMethod]
    public void TryCheckListTwice_SecondRun_ClearsPreviousReclassificationFlags()
    {
        using NorthPoleDbContext context = CreateContext();

        bool firstRunSucceeded = ClassificationService.TryCheckListTwice(
            context,
            () => 0.25,
            () => 0.75,
            out string? firstError);
        bool secondRunSucceeded = ClassificationService.TryCheckListTwice(
            context,
            () => 1.0,
            () => 0.0,
            out string? secondError);

        Assert.IsTrue(firstRunSucceeded, firstError);
        Assert.IsTrue(secondRunSucceeded, secondError);
        Assert.AreEqual(12, context.Children.Count(child => child.Status == true));
        Assert.AreEqual(0, context.Children.Count(child => child.WasReclassified));
    }

    private static NorthPoleDbContext CreateContext()
    {
        string databasePath = Path.Combine(Path.GetTempPath(), $"NorthPole-Test-{Guid.NewGuid():N}.db");
        var options = new DbContextOptionsBuilder<NorthPoleDbContext>()
            .UseSqlite($"Data Source={databasePath}")
            .Options;

        return new NorthPoleDbContext(options);
    }
}
