using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using Xunit;
using Xunit.Abstractions;

namespace GameLauncher.DAL.Tests;

public class MigrationsModelTests : DbContextTestsBase
{
    public MigrationsModelTests(ITestOutputHelper output) : base(output) { }
    [Fact]
    public async Task ModelSnapshot_IsInSyncWithCurrentModel()
    {
        // Arrange
        await using var dbx = CreateContext();

        // Assert
        var hasDifferences = dbx.Database.HasPendingModelChanges();
        Assert.False(
            hasDifferences,
            "Pending model changes detected. Add a new EF migration to keep snapshot in sync.");
    }
}