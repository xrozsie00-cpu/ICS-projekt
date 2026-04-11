using System;
using GameLauncher.BL.Facades;
using GameLauncher.BL.Mappers;
using GameLauncher.BL.Tests.Seeds;
using GameLauncher.DAL;
using GameLauncher.DAL.Entities;
using GameLauncher.DAL.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;
using Xunit.Abstractions;

namespace GameLauncher.BL.Tests.FacadeTests;

public abstract class FacadeTestsBase : IAsyncLifetime
{
    private readonly string _databasePath;
    protected readonly ITestOutputHelper Output;

    protected DbContextOptions<GameLauncherDbContext> Options { get; }

    protected FacadeTestsBase(ITestOutputHelper output)
    {
        Output = output;
        _databasePath = $"{GetType().FullName}_{Guid.NewGuid():N}.db";
        Options = new DbContextOptionsBuilder<GameLauncherDbContext>()
            .UseSqlite($"Data Source={_databasePath}")
            .Options;
    }

    // ── IAsyncLifetime ────────────────────────────────────────────────────────

    public Task InitializeAsync()
    {
        Output.WriteLine($"[FacadeTestsBase] Creating DB: {_databasePath}");

        using var dbx = CreateDbContext();
        dbx.Database.EnsureDeleted();
        dbx.Database.EnsureCreated();
        SeedDatabase(dbx);
        dbx.SaveChanges();

        return Task.CompletedTask;
    }

    public Task DisposeAsync()
    {
        Output.WriteLine($"[FacadeTestsBase] Deleting DB: {_databasePath}");

        using var dbx = CreateDbContext();
        dbx.Database.EnsureDeleted();

        return Task.CompletedTask;
    }

    // ── Context / Facade factories ────────────────────────────────────────────

    protected GameLauncherDbContext CreateDbContext() =>
        new GameLauncherDbContext(Options);

    protected GameTitleFacade CreateGameTitleFacade(GameLauncherDbContext dbx) =>
        new GameTitleFacade(new GameTitleRepository(dbx), new GameTitleMapper());

    protected StudioFacade CreateStudioFacade(GameLauncherDbContext dbx) =>
        new StudioFacade(new StudioRepository(dbx), new StudioMapper());

    protected UserFacade CreateUserFacade(GameLauncherDbContext dbx) =>
        new UserFacade(new UserRepository(dbx), new UserMapper());

    protected LibraryFacade CreateLibraryFacade(GameLauncherDbContext dbx) =>
        new LibraryFacade(new LibraryRepository(dbx), new LibraryMapper());

    // ── Seed ──────────────────────────────────────────────────────────────────

    private static void SeedDatabase(GameLauncherDbContext dbx)
    {
        // Studios
        var rockstar = GameLauncherSeeds.StudioRockstar();
        var valve = GameLauncherSeeds.StudioValve();
        dbx.Studios.AddRange(rockstar, valve);

        // Users
        var alice = GameLauncherSeeds.UserAlice();
        var bob = GameLauncherSeeds.UserBob();
        dbx.Users.AddRange(alice, bob);

        // Games
        var gta = GameLauncherSeeds.GameGta();
        var halfLife = GameLauncherSeeds.GameHalfLife();
        dbx.GameTitles.AddRange(gta, halfLife);

        // Libraries
        var aliceLib = GameLauncherSeeds.LibraryAliceMain();
        var bobLib = GameLauncherSeeds.LibraryBobFaves();
        dbx.Libraries.AddRange(aliceLib, bobLib);

        // Library–Game links
        dbx.LibraryGameTitles.AddRange(
            new LibraryGameTitleEntity
            {
                Id = GameLauncherSeeds.LinkAliceGtaId,
                LibraryId = GameLauncherSeeds.LibraryAliceMainId,
                GameTitleId = GameLauncherSeeds.GameGtaId,
                Library = aliceLib,
                GameTitle = gta
            },
            new LibraryGameTitleEntity
            {
                Id = GameLauncherSeeds.LinkAliceHalfLifeId,
                LibraryId = GameLauncherSeeds.LibraryAliceMainId,
                GameTitleId = GameLauncherSeeds.GameHalfLifeId,
                Library = aliceLib,
                GameTitle = halfLife
            },
            new LibraryGameTitleEntity
            {
                Id = GameLauncherSeeds.LinkBobGtaId,
                LibraryId = GameLauncherSeeds.LibraryBobFavesId,
                GameTitleId = GameLauncherSeeds.GameGtaId,
                Library = bobLib,
                GameTitle = gta
            }
        );
    }
}
