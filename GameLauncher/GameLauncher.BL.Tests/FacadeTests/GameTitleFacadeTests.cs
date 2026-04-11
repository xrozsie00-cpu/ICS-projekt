using GameLauncher.BL.Models;
using GameLauncher.BL.Tests.Seeds;
using Microsoft.EntityFrameworkCore;
using Xunit;
using Xunit.Abstractions;

namespace GameLauncher.BL.Tests.FacadeTests;

public class GameTitleFacadeTests : FacadeTestsBase
{
    public GameTitleFacadeTests(ITestOutputHelper output) : base(output) { }

    // ── GetGameList ───────────────────────────────────────────────────────────

    [Fact]
    public void GetGameList_ReturnsAllSeededGames()
    {
        using var dbx = CreateDbContext();
        var facade = CreateGameTitleFacade(dbx);

        var list = facade.GetGameList();

        Assert.Equal(2, list.Count);
    }

    [Fact]
    public void GetGameList_ContainsSeededGta()
    {
        using var dbx = CreateDbContext();
        var facade = CreateGameTitleFacade(dbx);

        var list = facade.GetGameList();

        var item = list.Single(g => g.Id == GameLauncherSeeds.GameGtaId);
        Assert.Equal("GTA V", item.Name);
        Assert.Equal("Action", item.Category);
        Assert.Equal("Rockstar Games", item.StudioName);
    }

    // ── GetGameDetail ─────────────────────────────────────────────────────────

    [Fact]
    public void GetGameDetail_ExistingId_ReturnsCorrectDetail()
    {
        using var dbx = CreateDbContext();
        var facade = CreateGameTitleFacade(dbx);

        var detail = facade.GetGameDetail(GameLauncherSeeds.GameHalfLifeId);

        Assert.NotNull(detail);
        Assert.Equal("Half-Life 2", detail!.Name);
        Assert.Equal("Iconic FPS", detail.Description);
        Assert.Equal(16, detail.PegiRating);
        Assert.Equal("Shooter", detail.Category);
        Assert.Equal(GameLauncherSeeds.StudioValveId, detail.StudioId);
        Assert.Equal("Valve", detail.StudioName);
    }

    [Fact]
    public void GetGameDetail_NonExistingId_ReturnsNull()
    {
        using var dbx = CreateDbContext();
        var facade = CreateGameTitleFacade(dbx);

        var detail = facade.GetGameDetail(Guid.NewGuid());

        Assert.Null(detail);
    }

    // ── Create ────────────────────────────────────────────────────────────────

    [Fact]
    public void Create_NewGame_PersistedAndReturnedWithId()
    {
        using var dbx = CreateDbContext();
        var facade = CreateGameTitleFacade(dbx);

        var model = new GameTitleDetailModel
        {
            Id = Guid.Empty,
            Name = "Red Dead Redemption 2",
            Description = "Western open-world",
            PegiRating = 18,
            Category = "Action",
            StudioId = GameLauncherSeeds.StudioRockstarId
        };

        var created = facade.Create(model);

        Assert.NotEqual(Guid.Empty, created.Id);
        Assert.Equal("Red Dead Redemption 2", created.Name);
        Assert.Equal("Rockstar Games", created.StudioName);

        using var verify = CreateDbContext();
        var fromDb = verify.GameTitles.Find(created.Id);
        Assert.NotNull(fromDb);
        Assert.Equal("Red Dead Redemption 2", fromDb!.Name);
    }

    [Fact]
    public void Create_GameWithoutStudio_PersistedWithNullStudio()
    {
        using var dbx = CreateDbContext();
        var facade = CreateGameTitleFacade(dbx);

        var model = new GameTitleDetailModel
        {
            Id = Guid.Empty,
            Name = "Indie Gem"
        };

        var created = facade.Create(model);

        Assert.NotEqual(Guid.Empty, created.Id);
        Assert.Null(created.StudioId);
        Assert.Null(created.StudioName);
    }

    // ── Update ────────────────────────────────────────────────────────────────

    [Fact]
    public void Update_ExistingGame_ChangesArePersisted()
    {
        using var dbx = CreateDbContext();
        var facade = CreateGameTitleFacade(dbx);

        var updated = facade.Update(new GameTitleDetailModel
        {
            Id = GameLauncherSeeds.GameGtaId,
            Name = "GTA VI",
            Description = "Next-gen crime",
            PegiRating = 18,
            Category = "Action",
            StudioId = GameLauncherSeeds.StudioRockstarId
        });

        Assert.Equal("GTA VI", updated.Name);
        Assert.Equal("Next-gen crime", updated.Description);

        using var verify = CreateDbContext();
        var fromDb = verify.GameTitles.Find(GameLauncherSeeds.GameGtaId);
        Assert.Equal("GTA VI", fromDb!.Name);
    }

    [Fact]
    public void Update_NonExistingGame_ThrowsInvalidOperationException()
    {
        using var dbx = CreateDbContext();
        var facade = CreateGameTitleFacade(dbx);

        Assert.Throws<InvalidOperationException>(() =>
            facade.Update(new GameTitleDetailModel
            {
                Id = Guid.NewGuid(),
                Name = "Ghost"
            }));
    }

    // ── Delete ────────────────────────────────────────────────────────────────

    [Fact]
    public void Delete_ExistingGame_RemovedFromDatabase()
    {
        using var dbx = CreateDbContext();
        var facade = CreateGameTitleFacade(dbx);

        facade.Delete(GameLauncherSeeds.GameHalfLifeId);

        using var verify = CreateDbContext();
        Assert.False(verify.GameTitles.Any(g => g.Id == GameLauncherSeeds.GameHalfLifeId));
    }

    [Fact]
    public void Delete_NonExistingId_ThrowsInvalidOperationException()
    {
        using var dbx = CreateDbContext();
        var facade = CreateGameTitleFacade(dbx);

        Assert.Throws<InvalidOperationException>(() => facade.Delete(Guid.NewGuid()));
    }

    // ── Edge cases ────────────────────────────────────────────────────────────────

    [Fact]
    public void GameTitle_Create_WithNonExistentStudioId_ThrowsDbException()
    {
        using var dbx = CreateDbContext();
        var facade = CreateGameTitleFacade(dbx);

        Assert.ThrowsAny<Exception>(() =>
            facade.Create(new GameTitleDetailModel
            {
                Id = Guid.Empty,
                Name = "Ghost Game",
                StudioId = Guid.NewGuid()
            }));
    }

    [Fact]
    public void GameTitle_Update_ChangeStudio_PersistsNewStudio()
    {
        using var dbx = CreateDbContext();
        var facade = CreateGameTitleFacade(dbx);

        var updated = facade.Update(new GameTitleDetailModel
        {
            Id = GameLauncherSeeds.GameGtaId,
            Name = "GTA V",
            PegiRating = 18,
            StudioId = GameLauncherSeeds.StudioValveId
        });

        Assert.Equal(GameLauncherSeeds.StudioValveId, updated.StudioId);
        Assert.Equal("Valve", updated.StudioName);

        using var verify = CreateDbContext();
        var fromDb = verify.GameTitles.Find(GameLauncherSeeds.GameGtaId);
        Assert.Equal(GameLauncherSeeds.StudioValveId, fromDb!.StudioId);
    }

    [Fact]
    public void GameTitle_Update_RemoveStudio_StudioIdBecomesNull()
    {
        using var dbx = CreateDbContext();
        var facade = CreateGameTitleFacade(dbx);

        var updated = facade.Update(new GameTitleDetailModel
        {
            Id = GameLauncherSeeds.GameGtaId,
            Name = "GTA V",
            PegiRating = 18,
            StudioId = null
        });

        Assert.Null(updated.StudioId);
        Assert.Null(updated.StudioName);
    }

    [Fact]
    public void GameTitle_GetGameList_WhenNoGamesExist_ReturnsEmptyList()
    {
        using var dbx = CreateDbContext();
        var facade = CreateGameTitleFacade(dbx);

        facade.Delete(GameLauncherSeeds.GameGtaId);
        facade.Delete(GameLauncherSeeds.GameHalfLifeId);

        using var dbx2 = CreateDbContext();
        var list = CreateGameTitleFacade(dbx2).GetGameList();

        Assert.Empty(list);
    }

    [Fact]
    public void GameTitle_Delete_GameInMultipleLibraries_CascadesJoinEntries()
    {
        using var dbx = CreateDbContext();
        var facade = CreateGameTitleFacade(dbx);

        facade.Delete(GameLauncherSeeds.GameGtaId);

        using var verify = CreateDbContext();

        Assert.False(verify.LibraryGameTitles.Any(j => j.GameTitleId == GameLauncherSeeds.GameGtaId));
        Assert.True(verify.Libraries.Any(l => l.Id == GameLauncherSeeds.LibraryAliceMainId));
    }

    [Fact]
    public void GameTitle_Create_MultipleGamesWithSameName_BothPersisted()
    {
        using var dbx = CreateDbContext();
        var facade = CreateGameTitleFacade(dbx);

        var first = facade.Create(new GameTitleDetailModel { Id = Guid.Empty, Name = "Duplicate" });
        var second = facade.Create(new GameTitleDetailModel { Id = Guid.Empty, Name = "Duplicate" });

        Assert.NotEqual(first.Id, second.Id);

        using var verify = CreateDbContext();
        Assert.Equal(2, verify.GameTitles.Count(g => g.Name == "Duplicate"));
    }
}