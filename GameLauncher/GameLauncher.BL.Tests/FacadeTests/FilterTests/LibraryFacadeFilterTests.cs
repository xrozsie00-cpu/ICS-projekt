using GameLauncher.BL.Models;
using GameLauncher.BL.Models.QueryModels;
using GameLauncher.BL.Tests.FacadeTests;
using GameLauncher.BL.Tests.Seeds;
using Xunit.Abstractions;

namespace GameLauncher.BL.Tests.FacadeTests.FilterTests;

public class LibraryFacadeFilterTests : FacadeTestsBase
{
    public LibraryFacadeFilterTests(ITestOutputHelper output) : base(output) { }

    // ── No filter ─────────────────────────────────────────────────────────────

    [Fact]
    public void GetLibraryList_NoQuery_ReturnsAllLibraries()
    {
        using var dbx = CreateDbContext();
        var facade = CreateLibraryFacade(dbx);

        var result = facade.GetLibraryList(new LibraryListQueryModel());

        Assert.Equal(2, result.Count);
    }

    // ── SearchText ────────────────────────────────────────────────────────────

    [Fact]
    public void GetLibraryList_SearchText_MatchesLibraryName()
    {
        using var dbx = CreateDbContext();
        var facade = CreateLibraryFacade(dbx);

        var result = facade.GetLibraryList(new LibraryListQueryModel { SearchText = "Alice" });

        Assert.Single(result);
        Assert.Equal("Alice's Main Library", result[0].Name);
    }

    [Fact]
    public void GetLibraryList_SearchText_MatchesOwnerUsername()
    {
        using var dbx = CreateDbContext();
        var facade = CreateLibraryFacade(dbx);

        var result = facade.GetLibraryList(new LibraryListQueryModel { SearchText = "bob" });

        Assert.Single(result);
        Assert.Equal("Bob's Favourites", result[0].Name);
    }

    [Fact]
    public void GetLibraryList_SearchText_NoMatch_ReturnsEmpty()
    {
        using var dbx = CreateDbContext();
        var facade = CreateLibraryFacade(dbx);

        var result = facade.GetLibraryList(new LibraryListQueryModel { SearchText = "zzznomatch" });

        Assert.Empty(result);
    }

    [Fact]
    public void GetLibraryList_SearchText_Whitespace_TreatedAsNoFilter()
    {
        using var dbx = CreateDbContext();
        var facade = CreateLibraryFacade(dbx);

        var result = facade.GetLibraryList(new LibraryListQueryModel { SearchText = "   " });

        Assert.Equal(2, result.Count);
    }

    // ── Name filter ───────────────────────────────────────────────────────────

    [Fact]
    public void GetLibraryList_FilterByName_PartialMatch()
    {
        using var dbx = CreateDbContext();
        var facade = CreateLibraryFacade(dbx);

        var result = facade.GetLibraryList(new LibraryListQueryModel { Name = "Favourites" });

        Assert.Single(result);
        Assert.Equal("Bob's Favourites", result[0].Name);
    }

    [Fact]
    public void GetLibraryList_FilterByName_NoMatch_ReturnsEmpty()
    {
        using var dbx = CreateDbContext();
        var facade = CreateLibraryFacade(dbx);

        var result = facade.GetLibraryList(new LibraryListQueryModel { Name = "Wishlist" });

        Assert.Empty(result);
    }

    // ── OwnerUsername filter ──────────────────────────────────────────────────

    [Fact]
    public void GetLibraryList_FilterByOwnerUsername_ReturnsOnlyThatUsersLibraries()
    {
        using var dbx = CreateDbContext();
        var facade = CreateLibraryFacade(dbx);

        var result = facade.GetLibraryList(new LibraryListQueryModel { OwnerUsername = "alice" });

        Assert.Single(result);
        Assert.Equal("Alice's Main Library", result[0].Name);
    }

    [Fact]
    public void GetLibraryList_FilterByOwnerUsername_PartialMatch()
    {
        using var dbx = CreateDbContext();
        var facade = CreateLibraryFacade(dbx);

        var result = facade.GetLibraryList(new LibraryListQueryModel { OwnerUsername = "ob" });

        Assert.Single(result);
        Assert.Equal("Bob's Favourites", result[0].Name);
    }

    [Fact]
    public void GetLibraryList_FilterByOwnerUsername_NoMatch_ReturnsEmpty()
    {
        using var dbx = CreateDbContext();
        var facade = CreateLibraryFacade(dbx);

        var result = facade.GetLibraryList(new LibraryListQueryModel { OwnerUsername = "charlie" });

        Assert.Empty(result);
    }

    // ── UserId filter ─────────────────────────────────────────────────────────

    [Fact]
    public void GetLibraryList_FilterByUserId_ReturnsOnlyThatUsersLibraries()
    {
        using var dbx = CreateDbContext();
        var facade = CreateLibraryFacade(dbx);

        var result = facade.GetLibraryList(new LibraryListQueryModel
        {
            UserId = GameLauncherSeeds.UserAliceId
        });

        Assert.Single(result);
        Assert.Equal("Alice's Main Library", result[0].Name);
    }

    [Fact]
    public void GetLibraryList_FilterByUserId_NonExistentUser_ReturnsEmpty()
    {
        using var dbx = CreateDbContext();
        var facade = CreateLibraryFacade(dbx);

        var result = facade.GetLibraryList(new LibraryListQueryModel { UserId = Guid.NewGuid() });

        Assert.Empty(result);
    }

    // ── GameTitleId filter ────────────────────────────────────────────────────

    [Fact]
    public void GetLibraryList_FilterByGameTitleId_ReturnsLibrariesContainingGame()
    {
        using var dbx = CreateDbContext();
        var facade = CreateLibraryFacade(dbx);

        var result = facade.GetLibraryList(new LibraryListQueryModel
        {
            GameTitleId = GameLauncherSeeds.GameGtaId
        });

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void GetLibraryList_FilterByGameTitleId_GameInOnlyOneLibrary()
    {
        using var dbx = CreateDbContext();
        var facade = CreateLibraryFacade(dbx);

        var result = facade.GetLibraryList(new LibraryListQueryModel
        {
            GameTitleId = GameLauncherSeeds.GameHalfLifeId
        });

        Assert.Single(result);
        Assert.Equal("Alice's Main Library", result[0].Name);
    }

    [Fact]
    public void GetLibraryList_FilterByGameTitleId_GameNotInAnyLibrary_ReturnsEmpty()
    {
        using var dbx = CreateDbContext();
        var facade = CreateLibraryFacade(dbx);

        var result = facade.GetLibraryList(new LibraryListQueryModel { GameTitleId = Guid.NewGuid() });

        Assert.Empty(result);
    }

    // ── GamesCount filter ─────────────────────────────────────────────────────

    [Fact]
    public void GetLibraryList_FilterByMinGamesCount_ExcludesLibrariesWithFewerGames()
    {
        using var dbx = CreateDbContext();
        var facade = CreateLibraryFacade(dbx);

        var result = facade.GetLibraryList(new LibraryListQueryModel { MinGamesCount = 2 });

        Assert.Single(result);
        Assert.Equal("Alice's Main Library", result[0].Name);
    }

    [Fact]
    public void GetLibraryList_FilterByMaxGamesCount_ExcludesLibrariesWithMoreGames()
    {
        using var dbx = CreateDbContext();
        var facade = CreateLibraryFacade(dbx);

        var result = facade.GetLibraryList(new LibraryListQueryModel { MaxGamesCount = 1 });

        Assert.Single(result);
        Assert.Equal("Bob's Favourites", result[0].Name);
    }

    [Fact]
    public void GetLibraryList_FilterByGamesCountRange_BothLibrariesIncluded()
    {
        using var dbx = CreateDbContext();
        var facade = CreateLibraryFacade(dbx);

        var result = facade.GetLibraryList(new LibraryListQueryModel
        {
            MinGamesCount = 1,
            MaxGamesCount = 2
        });

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void GetLibraryList_FilterByGamesCountRange_TooNarrow_ReturnsEmpty()
    {
        using var dbx = CreateDbContext();
        var facade = CreateLibraryFacade(dbx);

        var result = facade.GetLibraryList(new LibraryListQueryModel
        {
            MinGamesCount = 5,
            MaxGamesCount = 10
        });

        Assert.Empty(result);
    }

    // ── Sorting ───────────────────────────────────────────────────────────────

    [Fact]
    public void GetLibraryList_SortByName_Ascending()
    {
        using var dbx = CreateDbContext();
        var facade = CreateLibraryFacade(dbx);

        var result = facade.GetLibraryList(new LibraryListQueryModel
        {
            SortBy = "name",
            SortDirection = SortDirection.Ascending
        });

        Assert.Equal("Alice's Main Library", result[0].Name);
        Assert.Equal("Bob's Favourites", result[1].Name);
    }

    [Fact]
    public void GetLibraryList_SortByName_Descending()
    {
        using var dbx = CreateDbContext();
        var facade = CreateLibraryFacade(dbx);

        var result = facade.GetLibraryList(new LibraryListQueryModel
        {
            SortBy = "name",
            SortDirection = SortDirection.Descending
        });

        Assert.Equal("Bob's Favourites", result[0].Name);
        Assert.Equal("Alice's Main Library", result[1].Name);
    }

    [Fact]
    public void GetLibraryList_SortByOwner_Ascending()
    {
        using var dbx = CreateDbContext();
        var facade = CreateLibraryFacade(dbx);

        var result = facade.GetLibraryList(new LibraryListQueryModel
        {
            SortBy = "owner",
            SortDirection = SortDirection.Ascending
        });

        Assert.Equal("Alice's Main Library", result[0].Name);
        Assert.Equal("Bob's Favourites", result[1].Name);
    }

    [Fact]
    public void GetLibraryList_SortByGamesCount_Descending_LargestFirst()
    {
        using var dbx = CreateDbContext();
        var facade = CreateLibraryFacade(dbx);

        var result = facade.GetLibraryList(new LibraryListQueryModel
        {
            SortBy = "games",
            SortDirection = SortDirection.Descending
        });

        Assert.Equal("Alice's Main Library", result[0].Name);
        Assert.Equal("Bob's Favourites", result[1].Name);
    }

    [Fact]
    public void GetLibraryList_SortByGamesCount_Ascending_SmallestFirst()
    {
        using var dbx = CreateDbContext();
        var facade = CreateLibraryFacade(dbx);

        var result = facade.GetLibraryList(new LibraryListQueryModel
        {
            SortBy = "games",
            SortDirection = SortDirection.Ascending
        });

        Assert.Equal("Bob's Favourites", result[0].Name);
        Assert.Equal("Alice's Main Library", result[1].Name);
    }

    [Fact]
    public void GetLibraryList_UnknownSortBy_DefaultsToNameSort()
    {
        using var dbx = CreateDbContext();
        var facade = CreateLibraryFacade(dbx);

        var result = facade.GetLibraryList(new LibraryListQueryModel { SortBy = "unknown" });

        Assert.Equal("Alice's Main Library", result[0].Name);
        Assert.Equal("Bob's Favourites", result[1].Name);
    }

    // ── Combined filters ──────────────────────────────────────────────────────

    [Fact]
    public void GetLibraryList_UserIdAndGameTitleId_Combined()
    {
        using var dbx = CreateDbContext();
        var facade = CreateLibraryFacade(dbx);

        var result = facade.GetLibraryList(new LibraryListQueryModel
        {
            UserId = GameLauncherSeeds.UserAliceId,
            GameTitleId = GameLauncherSeeds.GameGtaId
        });

        Assert.Single(result);
        Assert.Equal("Alice's Main Library", result[0].Name);
    }

    [Fact]
    public void GetLibraryList_OwnerUsernameAndMinGamesCount_Combined()
    {
        using var dbx = CreateDbContext();
        var facade = CreateLibraryFacade(dbx);

        var result = facade.GetLibraryList(new LibraryListQueryModel
        {
            OwnerUsername = "bob",
            MinGamesCount = 2
        });

        Assert.Empty(result);
    }
}