using GameLauncher.BL.Models;
using GameLauncher.BL.Tests.Seeds;
using Xunit;
using Xunit.Abstractions;

namespace GameLauncher.BL.Tests.FacadeTests;

public class StudioFacadeTests : FacadeTestsBase
{
    public StudioFacadeTests(ITestOutputHelper output) : base(output) { }

    // ── GetStudioList ─────────────────────────────────────────────────────────

    [Fact]
    public void GetStudioList_ReturnsAllSeededStudios()
    {
        using var dbx = CreateDbContext();
        var facade = CreateStudioFacade(dbx);

        var list = facade.GetStudioList();

        Assert.Equal(2, list.Count);
    }

    [Fact]
    public void GetStudioList_ContainsRockstar()
    {
        using var dbx = CreateDbContext();
        var facade = CreateStudioFacade(dbx);

        var list = facade.GetStudioList();

        Assert.Contains(list, s => s.Id == GameLauncherSeeds.StudioRockstarId && s.Name == "Rockstar Games");
    }

    // ── GetStudioDetail ───────────────────────────────────────────────────────

    [Fact]
    public void GetStudioDetail_ExistingId_ReturnsDetailWithGames()
    {
        using var dbx = CreateDbContext();
        var facade = CreateStudioFacade(dbx);

        var detail = facade.GetStudioDetail(GameLauncherSeeds.StudioRockstarId);

        Assert.NotNull(detail);
        Assert.Equal("Rockstar Games", detail!.Name);
        Assert.Equal("US", detail.Country);
        Assert.Single(detail.Games);
        Assert.Equal("GTA V", detail.Games[0].Name);
    }

    [Fact]
    public void GetStudioDetail_NonExistingId_ReturnsNull()
    {
        using var dbx = CreateDbContext();
        var facade = CreateStudioFacade(dbx);

        var detail = facade.GetStudioDetail(Guid.NewGuid());

        Assert.Null(detail);
    }

    // ── Create ────────────────────────────────────────────────────────────────

    [Fact]
    public void Create_NewStudio_PersistedAndReturned()
    {
        using var dbx = CreateDbContext();
        var facade = CreateStudioFacade(dbx);

        var model = new StudioDetailModel
        {
            Id = Guid.Empty,
            Name = "CD Projekt Red",
            Description = "Polish RPG masters",
            Country = "PL"
        };

        var created = facade.Create(model);

        Assert.NotEqual(Guid.Empty, created.Id);
        Assert.Equal("CD Projekt Red", created.Name);
        Assert.Equal("PL", created.Country);
        Assert.Empty(created.Games);

        using var verify = CreateDbContext();
        Assert.True(verify.Studios.Any(s => s.Id == created.Id));
    }

    // ── Update ────────────────────────────────────────────────────────────────

    [Fact]
    public void Update_ExistingStudio_ChangesArePersisted()
    {
        using var dbx = CreateDbContext();
        var facade = CreateStudioFacade(dbx);

        var updated = facade.Update(new StudioDetailModel
        {
            Id = GameLauncherSeeds.StudioValveId,
            Name = "Valve Corporation",
            Description = "Steam creators",
            Country = "US"
        });

        Assert.Equal("Valve Corporation", updated.Name);
        Assert.Equal("Steam creators", updated.Description);

        using var verify = CreateDbContext();
        var fromDb = verify.Studios.Find(GameLauncherSeeds.StudioValveId);
        Assert.Equal("Valve Corporation", fromDb!.Name);
    }

    [Fact]
    public void Update_NonExistingStudio_ThrowsInvalidOperationException()
    {
        using var dbx = CreateDbContext();
        var facade = CreateStudioFacade(dbx);

        Assert.Throws<InvalidOperationException>(() =>
            facade.Update(new StudioDetailModel { Id = Guid.NewGuid(), Name = "Ghost Studio" }));
    }

    // ── Delete ────────────────────────────────────────────────────────────────

    [Fact]
    public void Delete_ExistingStudio_RemovedFromDatabase()
    {
        using var dbx = CreateDbContext();
        var facade = CreateStudioFacade(dbx);

        facade.Delete(GameLauncherSeeds.StudioValveId);

        using var verify = CreateDbContext();
        Assert.False(verify.Studios.Any(s => s.Id == GameLauncherSeeds.StudioValveId));
    }

    [Fact]
    public void Delete_Studio_GamesStillExistWithNullStudio()
    {
        using var dbx = CreateDbContext();
        var facade = CreateStudioFacade(dbx);

        facade.Delete(GameLauncherSeeds.StudioValveId);

        using var verify = CreateDbContext();
        var game = verify.GameTitles.Find(GameLauncherSeeds.GameHalfLifeId);
        Assert.NotNull(game);
        Assert.Null(game!.StudioId);
    }

    [Fact]
    public void Delete_NonExistingId_ThrowsInvalidOperationException()
    {
        using var dbx = CreateDbContext();
        var facade = CreateStudioFacade(dbx);

        Assert.Throws<InvalidOperationException>(() => facade.Delete(Guid.NewGuid()));
    }

    // ── Edge cases ────────────────────────────────────────────────────────────────

    [Fact]
    public void Studio_Delete_StudioWithNoGames_Succeeds()
    {
        using var dbx = CreateDbContext();
        var studioFacade = CreateStudioFacade(dbx);

        var created = studioFacade.Create(new StudioDetailModel
        {
            Id = Guid.Empty,
            Name = "Empty Studio"
        });

        using var dbx2 = CreateDbContext();
        CreateStudioFacade(dbx2).Delete(created.Id);

        using var verify = CreateDbContext();
        Assert.False(verify.Studios.Any(s => s.Id == created.Id));
    }

    [Fact]
    public void Studio_GetDetail_AfterAllGamesDeleted_GamesListIsEmpty()
    {
        using var dbx = CreateDbContext();
        var gameFacade = CreateGameTitleFacade(dbx);

        gameFacade.Delete(GameLauncherSeeds.GameHalfLifeId);

        using var dbx2 = CreateDbContext();
        var detail = CreateStudioFacade(dbx2).GetStudioDetail(GameLauncherSeeds.StudioValveId);

        Assert.NotNull(detail);
        Assert.Empty(detail!.Games);
    }

    [Fact]
    public void Studio_Update_NullCountry_PersistsNull()
    {
        using var dbx = CreateDbContext();
        var facade = CreateStudioFacade(dbx);

        facade.Update(new StudioDetailModel
        {
            Id = GameLauncherSeeds.StudioRockstarId,
            Name = "Rockstar Games",
            Country = null
        });

        using var verify = CreateDbContext();
        var fromDb = verify.Studios.Find(GameLauncherSeeds.StudioRockstarId);
        Assert.Null(fromDb!.Country);
    }
}
