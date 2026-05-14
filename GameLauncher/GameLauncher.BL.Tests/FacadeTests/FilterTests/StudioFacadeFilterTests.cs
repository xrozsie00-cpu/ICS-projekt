using GameLauncher.BL.Models;
using GameLauncher.BL.Models.QueryModels;
using GameLauncher.BL.Tests.FacadeTests;
using GameLauncher.BL.Tests.Seeds;
using Xunit.Abstractions;

namespace GameLauncher.BL.Tests.FacadeTests.FilterTests;

public class StudioFacadeFilterTests : FacadeTestsBase
{
    public StudioFacadeFilterTests(ITestOutputHelper output) : base(output) { }

    // ── No filter ─────────────────────────────────────────────────────────────

    [Fact]
    public void GetStudioList_NoQuery_ReturnsAllStudios()
    {
        using var dbx = CreateDbContext();
        var facade = CreateStudioFacade(dbx);

        var result = facade.GetStudioList(new StudioListQueryModel());

        Assert.Equal(2, result.Count);
    }

    // ── SearchText ────────────────────────────────────────────────────────────

    [Fact]
    public void GetStudioList_SearchText_MatchesName()
    {
        using var dbx = CreateDbContext();
        var facade = CreateStudioFacade(dbx);

        var result = facade.GetStudioList(new StudioListQueryModel { SearchText = "Valve" });

        Assert.Single(result);
        Assert.Equal("Valve", result[0].Name);
    }

    [Fact]
    public void GetStudioList_SearchText_MatchesDescription()
    {
        using var dbx = CreateDbContext();
        var facade = CreateStudioFacade(dbx);

        var result = facade.GetStudioList(new StudioListQueryModel { SearchText = "Open-world" });

        Assert.Single(result);
        Assert.Equal("Rockstar Games", result[0].Name);
    }

    [Fact]
    public void GetStudioList_SearchText_MatchesCountry()
    {
        using var dbx = CreateDbContext();
        var facade = CreateStudioFacade(dbx);

        var result = facade.GetStudioList(new StudioListQueryModel { SearchText = "US" });

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void GetStudioList_SearchText_NoMatch_ReturnsEmpty()
    {
        using var dbx = CreateDbContext();
        var facade = CreateStudioFacade(dbx);

        var result = facade.GetStudioList(new StudioListQueryModel { SearchText = "zzznomatch" });

        Assert.Empty(result);
    }

    [Fact]
    public void GetStudioList_SearchText_Whitespace_TreatedAsNoFilter()
    {
        using var dbx = CreateDbContext();
        var facade = CreateStudioFacade(dbx);

        var result = facade.GetStudioList(new StudioListQueryModel { SearchText = "   " });

        Assert.Equal(2, result.Count);
    }

    // ── Name filter ───────────────────────────────────────────────────────────

    [Fact]
    public void GetStudioList_FilterByName_PartialMatch()
    {
        using var dbx = CreateDbContext();
        var facade = CreateStudioFacade(dbx);

        var result = facade.GetStudioList(new StudioListQueryModel { Name = "Rockstar" });

        Assert.Single(result);
        Assert.Equal("Rockstar Games", result[0].Name);
    }

    [Fact]
    public void GetStudioList_FilterByName_NoMatch_ReturnsEmpty()
    {
        using var dbx = CreateDbContext();
        var facade = CreateStudioFacade(dbx);

        var result = facade.GetStudioList(new StudioListQueryModel { Name = "Ubisoft" });

        Assert.Empty(result);
    }

    // ── Description filter ────────────────────────────────────────────────────

    [Fact]
    public void GetStudioList_FilterByDescription_PartialMatch()
    {
        using var dbx = CreateDbContext();
        var facade = CreateStudioFacade(dbx);

        var result = facade.GetStudioList(new StudioListQueryModel { Description = "distribution" });

        Assert.Single(result);
        Assert.Equal("Valve", result[0].Name);
    }

    // ── Country filter ────────────────────────────────────────────────────────

    [Fact]
    public void GetStudioList_FilterByCountry_ExactMatch_ReturnsBothUsStudios()
    {
        using var dbx = CreateDbContext();
        var facade = CreateStudioFacade(dbx);

        var result = facade.GetStudioList(new StudioListQueryModel { Country = "US" });

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void GetStudioList_FilterByCountry_NoMatch_ReturnsEmpty()
    {
        using var dbx = CreateDbContext();
        var facade = CreateStudioFacade(dbx);

        var result = facade.GetStudioList(new StudioListQueryModel { Country = "PL" });

        Assert.Empty(result);
    }

    // ── GamesCount filter ─────────────────────────────────────────────────────

    [Fact]
    public void GetStudioList_FilterByMinGamesCount_ExcludesStudiosWithFewerGames()
    {
        using var dbx = CreateDbContext();
        var facade = CreateStudioFacade(dbx);

        var result = facade.GetStudioList(new StudioListQueryModel { MinGamesCount = 2 });

        Assert.Empty(result);
    }

    [Fact]
    public void GetStudioList_FilterByMinGamesCount_IncludesStudiosWithEnoughGames()
    {
        using var dbx = CreateDbContext();
        var facade = CreateStudioFacade(dbx);

        var result = facade.GetStudioList(new StudioListQueryModel { MinGamesCount = 1 });

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void GetStudioList_FilterByMaxGamesCount_ExcludesStudiosWithMoreGames()
    {
        using var dbx = CreateDbContext();
        var facade = CreateStudioFacade(dbx);

        var result = facade.GetStudioList(new StudioListQueryModel { MaxGamesCount = 0 });

        Assert.Empty(result);
    }

    [Fact]
    public void GetStudioList_FilterByMaxGamesCount_IncludesStudiosWithinLimit()
    {
        using var dbx = CreateDbContext();
        var facade = CreateStudioFacade(dbx);

        var result = facade.GetStudioList(new StudioListQueryModel { MaxGamesCount = 1 });

        Assert.Equal(2, result.Count);
    }

    // ── Sorting ───────────────────────────────────────────────────────────────

    [Fact]
    public void GetStudioList_SortByName_Ascending()
    {
        using var dbx = CreateDbContext();
        var facade = CreateStudioFacade(dbx);

        var result = facade.GetStudioList(new StudioListQueryModel
        {
            SortBy = "name",
            SortDirection = SortDirection.Ascending
        });

        Assert.Equal("Rockstar Games", result[0].Name);
        Assert.Equal("Valve", result[1].Name);
    }

    [Fact]
    public void GetStudioList_SortByName_Descending()
    {
        using var dbx = CreateDbContext();
        var facade = CreateStudioFacade(dbx);

        var result = facade.GetStudioList(new StudioListQueryModel
        {
            SortBy = "name",
            SortDirection = SortDirection.Descending
        });

        Assert.Equal("Valve", result[0].Name);
        Assert.Equal("Rockstar Games", result[1].Name);
    }

    [Fact]
    public void GetStudioList_SortByCountry_Ascending()
    {
        using var dbx = CreateDbContext();
        var facade = CreateStudioFacade(dbx);

        var result = facade.GetStudioList(new StudioListQueryModel
        {
            SortBy = "country",
            SortDirection = SortDirection.Ascending
        });

        Assert.Equal("Rockstar Games", result[0].Name);
        Assert.Equal("Valve", result[1].Name);
    }

    [Fact]
    public void GetStudioList_SortByGamesCount_Ascending()
    {
        using var dbx = CreateDbContext();
        var facade = CreateStudioFacade(dbx);

        var result = facade.GetStudioList(new StudioListQueryModel
        {
            SortBy = "gamescount",
            SortDirection = SortDirection.Ascending
        });

        Assert.Equal(2, result.Count);
        Assert.Equal("Rockstar Games", result[0].Name);
    }

    [Fact]
    public void GetStudioList_UnknownSortBy_DefaultsToNameSort()
    {
        using var dbx = CreateDbContext();
        var facade = CreateStudioFacade(dbx);

        var result = facade.GetStudioList(new StudioListQueryModel { SortBy = "unknown" });

        Assert.Equal("Rockstar Games", result[0].Name);
        Assert.Equal("Valve", result[1].Name);
    }

    // ── Combined filters ──────────────────────────────────────────────────────

    [Fact]
    public void GetStudioList_CountryAndMinGamesCount_Combined()
    {
        using var dbx = CreateDbContext();
        var facade = CreateStudioFacade(dbx);

        var result = facade.GetStudioList(new StudioListQueryModel
        {
            Country = "US",
            MinGamesCount = 1
        });

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void GetStudioList_NameAndCountry_NoMatch_ReturnsEmpty()
    {
        using var dbx = CreateDbContext();
        var facade = CreateStudioFacade(dbx);

        var result = facade.GetStudioList(new StudioListQueryModel
        {
            Name = "Valve",
            Country = "PL"
        });

        Assert.Empty(result);
    }
}