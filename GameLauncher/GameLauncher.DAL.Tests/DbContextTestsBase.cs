using Microsoft.EntityFrameworkCore;
using Xunit.Abstractions;

namespace GameLauncher.DAL.Tests;

public abstract class DbContextTestsBase : IAsyncLifetime
{
    private readonly string _databasePath;
    private readonly ITestOutputHelper _output;

    protected DbContextTestsBase(ITestOutputHelper output)
    {
        _output = output;
        _databasePath = $"{GetType().FullName}_{Guid.NewGuid():N}.db";
        Options = new DbContextOptionsBuilder<GameLauncherDbContext>()
            .UseSqlite($"Data Source={_databasePath}")
            .Options;
    }

    protected DbContextOptions<GameLauncherDbContext> Options { get; }

    public Task InitializeAsync()
    {
        _output.WriteLine($"Initializing DB {_databasePath}");
        using var dbx = new GameLauncherDbContext(Options);
        dbx.Database.EnsureDeleted();
        dbx.Database.EnsureCreated();
        return Task.CompletedTask;
    }

    public Task DisposeAsync()
    {
        _output.WriteLine($"Disposing DB {_databasePath}");
        using var dbx = new GameLauncherDbContext(Options);
        dbx.Database.EnsureDeleted();
        return Task.CompletedTask;
    }

    protected GameLauncherDbContext CreateContext() => new GameLauncherDbContext(Options);
}