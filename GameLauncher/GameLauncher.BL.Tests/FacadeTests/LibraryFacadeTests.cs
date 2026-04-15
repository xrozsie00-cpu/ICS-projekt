using GameLauncher.BL.Models;
using GameLauncher.BL.Tests.Seeds;
using GameLauncher.DAL.Entities;
using Xunit;
using Xunit.Abstractions;

namespace GameLauncher.BL.Tests.FacadeTests;

public class LibraryFacadeTests : FacadeTestsBase
{
    public LibraryFacadeTests(ITestOutputHelper output) : base(output) { }

    // ── GetLibraryList ────────────────────────────────────────────────────────

    [Fact]
    public void GetLibraryList_ReturnsAllSeededLibraries()
    {
        using var dbx = CreateDbContext();
        var facade = CreateLibraryFacade(dbx);

        var list = facade.GetLibraryList();

        Assert.Equal(2, list.Count);
    }

    [Fact]
    public void GetLibraryList_ContainsAliceAndBobLibraries()
    {
        using var dbx = CreateDbContext();
        var facade = CreateLibraryFacade(dbx);

        var list = facade.GetLibraryList();

        Assert.Contains(list, l => l.Id == GameLauncherSeeds.LibraryAliceMainId);
        Assert.Contains(list, l => l.Id == GameLauncherSeeds.LibraryBobFavesId);
    }

    // ── GetLibraryDetail ──────────────────────────────────────────────────────

    [Fact]
    public void GetLibraryDetail_AliceLibrary_ReturnsDetailWithTwoGames()
    {
        using var dbx = CreateDbContext();
        var facade = CreateLibraryFacade(dbx);

        var detail = facade.GetLibraryDetail(GameLauncherSeeds.LibraryAliceMainId);

        Assert.NotNull(detail);
        Assert.Equal("Alice's Main Library", detail!.Name);
        Assert.Equal(GameLauncherSeeds.UserAliceId, detail.UserId);
        Assert.Equal("alice", detail.UserName);
        Assert.Equal(2, detail.Games.Count);
    }

    [Fact]
    public void GetLibraryDetail_AliceLibrary_ContainsCorrectGames()
    {
        using var dbx = CreateDbContext();
        var facade = CreateLibraryFacade(dbx);

        var detail = facade.GetLibraryDetail(GameLauncherSeeds.LibraryAliceMainId);

        Assert.NotNull(detail);
        Assert.Contains(detail!.Games, g => g.Id == GameLauncherSeeds.GameGtaId);
        Assert.Contains(detail.Games, g => g.Id == GameLauncherSeeds.GameHalfLifeId);
    }

    [Fact]
    public void GetLibraryDetail_BobLibrary_ContainsOneGame()
    {
        using var dbx = CreateDbContext();
        var facade = CreateLibraryFacade(dbx);

        var detail = facade.GetLibraryDetail(GameLauncherSeeds.LibraryBobFavesId);

        Assert.NotNull(detail);
        Assert.Single(detail!.Games);
        Assert.Equal("GTA V", detail.Games[0].Name);
    }

    [Fact]
    public void GetLibraryDetail_GamesIncludeStudioName()
    {
        using var dbx = CreateDbContext();
        var facade = CreateLibraryFacade(dbx);

        var detail = facade.GetLibraryDetail(GameLauncherSeeds.LibraryAliceMainId);

        Assert.NotNull(detail);
        Assert.All(detail!.Games, g => Assert.False(string.IsNullOrEmpty(g.StudioName)));
    }

    [Fact]
    public void GetLibraryDetail_NonExistingId_ReturnsNull()
    {
        using var dbx = CreateDbContext();
        var facade = CreateLibraryFacade(dbx);

        var detail = facade.GetLibraryDetail(Guid.NewGuid());

        Assert.Null(detail);
    }

    // ── Create ────────────────────────────────────────────────────────────────

    [Fact]
    public void Create_NewLibrary_PersistedWithEmptyGameList()
    {
        using var dbx = CreateDbContext();
        var facade = CreateLibraryFacade(dbx);

        var model = new LibraryDetailModel
        {
            Id = Guid.Empty,
            Name = "Alice's Wishlist",
            UserId = GameLauncherSeeds.UserAliceId
        };

        var created = facade.Create(model);

        Assert.NotEqual(Guid.Empty, created.Id);
        Assert.Equal("Alice's Wishlist", created.Name);
        Assert.Equal(GameLauncherSeeds.UserAliceId, created.UserId);
        Assert.Empty(created.Games);

        using var verify = CreateDbContext();
        Assert.True(verify.Libraries.Any(l => l.Id == created.Id));
    }

    // ── Update ────────────────────────────────────────────────────────────────

    [Fact]
    public void Update_ExistingLibrary_NameChangePersisted()
    {
        using var dbx = CreateDbContext();
        var facade = CreateLibraryFacade(dbx);

        var updated = facade.Update(new LibraryDetailModel
        {
            Id = GameLauncherSeeds.LibraryAliceMainId,
            Name = "Alice's Renamed Library",
            UserId = GameLauncherSeeds.UserAliceId
        });

        Assert.Equal("Alice's Renamed Library", updated.Name);

        using var verify = CreateDbContext();
        var fromDb = verify.Libraries.Find(GameLauncherSeeds.LibraryAliceMainId);
        Assert.Equal("Alice's Renamed Library", fromDb!.Name);
    }

    [Fact]
    public void Update_NonExistingLibrary_ThrowsInvalidOperationException()
    {
        using var dbx = CreateDbContext();
        var facade = CreateLibraryFacade(dbx);

        Assert.Throws<InvalidOperationException>(() =>
            facade.Update(new LibraryDetailModel
            {
                Id = Guid.NewGuid(),
                Name = "Ghost",
                UserId = GameLauncherSeeds.UserAliceId
            }));
    }

    // ── Delete ────────────────────────────────────────────────────────────────

    [Fact]
    public void Delete_ExistingLibrary_RemovedFromDatabase()
    {
        using var dbx = CreateDbContext();
        var facade = CreateLibraryFacade(dbx);

        facade.Delete(GameLauncherSeeds.LibraryBobFavesId);

        using var verify = CreateDbContext();
        Assert.False(verify.Libraries.Any(l => l.Id == GameLauncherSeeds.LibraryBobFavesId));
    }

    [Fact]
    public void Delete_Library_CascadesJoinEntries_ButPreservesGames()
    {
        using var dbx = CreateDbContext();
        var facade = CreateLibraryFacade(dbx);

        facade.Delete(GameLauncherSeeds.LibraryBobFavesId);

        using var verify = CreateDbContext();
        Assert.False(verify.LibraryGameTitles.Any(j => j.LibraryId == GameLauncherSeeds.LibraryBobFavesId));
        Assert.True(verify.GameTitles.Any(g => g.Id == GameLauncherSeeds.GameGtaId));
    }

    [Fact]
    public void Delete_NonExistingId_ThrowsInvalidOperationException()
    {
        using var dbx = CreateDbContext();
        var facade = CreateLibraryFacade(dbx);

        Assert.Throws<InvalidOperationException>(() => facade.Delete(Guid.NewGuid()));
    }

    // ── Edge cases ────────────────────────────────────────────────────────────────

    [Fact]
    public void Library_Create_WithNonExistentUserId_ThrowsDbException()
    {
        using var dbx = CreateDbContext();
        var facade = CreateLibraryFacade(dbx);

        Assert.ThrowsAny<Exception>(() =>
            facade.Create(new LibraryDetailModel
            {
                Id = Guid.Empty,
                Name = "Ghost Library",
                UserId = Guid.NewGuid()
            }));
    }

    [Fact]
    public void Library_Create_MultipleLibrariesForSameUser_AllPersisted()
    {
        using var dbx = CreateDbContext();
        var facade = CreateLibraryFacade(dbx);

        facade.Create(new LibraryDetailModel { Id = Guid.Empty, Name = "Lib 2", UserId = GameLauncherSeeds.UserAliceId });
        facade.Create(new LibraryDetailModel { Id = Guid.Empty, Name = "Lib 3", UserId = GameLauncherSeeds.UserAliceId });

        using var verify = CreateDbContext();
        Assert.Equal(3, verify.Libraries.Count(l => l.UserId == GameLauncherSeeds.UserAliceId));
    }

    [Fact]
    public void Library_GetDetail_AfterGameDeleted_GameRemovedFromLibrary()
    {
        using var dbx = CreateDbContext();
        CreateGameTitleFacade(dbx).Delete(GameLauncherSeeds.GameHalfLifeId);

        using var dbx2 = CreateDbContext();
        var detail = CreateLibraryFacade(dbx2).GetLibraryDetail(GameLauncherSeeds.LibraryAliceMainId);

        Assert.NotNull(detail);
        Assert.Single(detail!.Games);
        Assert.DoesNotContain(detail.Games, g => g.Id == GameLauncherSeeds.GameHalfLifeId);
    }

    [Fact]
    public void Library_AddSameGameTwice_ThrowsUniqueConstraintViolation()
    {
        using var dbx = CreateDbContext();

        var duplicate = new LibraryGameTitleEntity
        {
            Id = Guid.NewGuid(),
            LibraryId = GameLauncherSeeds.LibraryAliceMainId,
            GameTitleId = GameLauncherSeeds.GameGtaId,
            Library = dbx.Libraries.Find(GameLauncherSeeds.LibraryAliceMainId)!,
            GameTitle = dbx.GameTitles.Find(GameLauncherSeeds.GameGtaId)!
        };

        dbx.LibraryGameTitles.Add(duplicate);
        Assert.ThrowsAny<Exception>(() => dbx.SaveChanges());
    }

    [Fact]
    public void Library_GetLibraryList_WhenNoLibrariesExist_ReturnsEmptyList()
    {
        using var dbx = CreateDbContext();
        var facade = CreateLibraryFacade(dbx);

        facade.Delete(GameLauncherSeeds.LibraryAliceMainId);
        facade.Delete(GameLauncherSeeds.LibraryBobFavesId);

        using var dbx2 = CreateDbContext();
        var list = CreateLibraryFacade(dbx2).GetLibraryList();

        Assert.Empty(list);
    }
}