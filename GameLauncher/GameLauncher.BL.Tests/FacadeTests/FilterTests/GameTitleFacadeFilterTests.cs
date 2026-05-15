using GameLauncher.BL.Models;
using GameLauncher.BL.Models.QueryModels;
using GameLauncher.BL.Tests.FacadeTests;
using GameLauncher.BL.Tests.Seeds;
using Xunit.Abstractions;

namespace GameLauncher.BL.Tests.FacadeTests.FilterTests;

public class GameTitleFacadeFilterTests : FacadeTestsBase
{
    public GameTitleFacadeFilterTests(ITestOutputHelper output) : base(output) { }


    
    [Fact]
    public void GetGameList_NoQuery_ReturnsAllGames()
    {
        using var dbx = CreateDbContext();
        var facade = CreateGameTitleFacade(dbx);

        var result = facade.GetGameList(new GameTitleListQueryModel());

        Assert.Equal(2, result.Count);
    }


    
    [Fact]
    public void GetGameList_SearchText_MatchesName()
    {
        using var dbx = CreateDbContext();
        var facade = CreateGameTitleFacade(dbx);

        var result = facade.GetGameList(new GameTitleListQueryModel { SearchText = "GTA" });

        Assert.Single(result);
        Assert.Equal("GTA V", result[0].Name);
    }

    [Fact]
    public void GetGameList_SearchText_MatchesDescription()
    {
        using var dbx = CreateDbContext();
        var facade = CreateGameTitleFacade(dbx);

        var result = facade.GetGameList(new GameTitleListQueryModel { SearchText = "Iconic" });

        Assert.Single(result);
        Assert.Equal("Half-Life 2", result[0].Name);
    }

    [Fact]
    public void GetGameList_SearchText_MatchesCategory()
    {
        using var dbx = CreateDbContext();
        var facade = CreateGameTitleFacade(dbx);

        var result = facade.GetGameList(new GameTitleListQueryModel { SearchText = "Shooter" });

        Assert.Single(result);
        Assert.Equal("Half-Life 2", result[0].Name);
    }

    [Fact]
    public void GetGameList_SearchText_MatchesStudioName()
    {
        using var dbx = CreateDbContext();
        var facade = CreateGameTitleFacade(dbx);

        var result = facade.GetGameList(new GameTitleListQueryModel { SearchText = "Valve" });

        Assert.Single(result);
        Assert.Equal("Half-Life 2", result[0].Name);
    }

    [Fact]
    public void GetGameList_SearchText_NoMatch_ReturnsEmpty()
    {
        using var dbx = CreateDbContext();
        var facade = CreateGameTitleFacade(dbx);

        var result = facade.GetGameList(new GameTitleListQueryModel { SearchText = "zzznomatch" });

        Assert.Empty(result);
    }

    [Fact]
    public void GetGameList_SearchText_Whitespace_TreatedAsNoFilter()
    {
        using var dbx = CreateDbContext();
        var facade = CreateGameTitleFacade(dbx);

        var result = facade.GetGameList(new GameTitleListQueryModel { SearchText = "   " });

        Assert.Equal(2, result.Count);
    }


    
    [Fact]
    public void GetGameList_FilterByCategory_ReturnsOnlyMatchingGames()
    {
        using var dbx = CreateDbContext();
        var facade = CreateGameTitleFacade(dbx);

        var result = facade.GetGameList(new GameTitleListQueryModel { Category = "Action" });

        Assert.Single(result);
        Assert.Equal("GTA V", result[0].Name);
    }

    [Fact]
    public void GetGameList_FilterByCategory_NoMatch_ReturnsEmpty()
    {
        using var dbx = CreateDbContext();
        var facade = CreateGameTitleFacade(dbx);

        var result = facade.GetGameList(new GameTitleListQueryModel { Category = "RPG" });

        Assert.Empty(result);
    }


    
    [Fact]
    public void GetGameList_FilterByStudioId_ReturnsOnlyThatStudiosGames()
    {
        using var dbx = CreateDbContext();
        var facade = CreateGameTitleFacade(dbx);

        var result = facade.GetGameList(new GameTitleListQueryModel
        {
            StudioId = GameLauncherSeeds.StudioValveId
        });

        Assert.Single(result);
        Assert.Equal("Half-Life 2", result[0].Name);
    }

    [Fact]
    public void GetGameList_FilterByStudioId_NonExistentStudio_ReturnsEmpty()
    {
        using var dbx = CreateDbContext();
        var facade = CreateGameTitleFacade(dbx);

        var result = facade.GetGameList(new GameTitleListQueryModel { StudioId = Guid.NewGuid() });

        Assert.Empty(result);
    }


    
    [Fact]
    public void GetGameList_FilterByMinPegi_ExcludesLowerRatedGames()
    {
        using var dbx = CreateDbContext();
        var facade = CreateGameTitleFacade(dbx);

        var result = facade.GetGameList(new GameTitleListQueryModel { MinPegiRating = 18 });

        Assert.Single(result);
        Assert.Equal("GTA V", result[0].Name);
    }

    [Fact]
    public void GetGameList_FilterByMaxPegi_ExcludesHigherRatedGames()
    {
        using var dbx = CreateDbContext();
        var facade = CreateGameTitleFacade(dbx);

        var result = facade.GetGameList(new GameTitleListQueryModel { MaxPegiRating = 16 });

        Assert.Single(result);
        Assert.Equal("Half-Life 2", result[0].Name);
    }

    [Fact]
    public void GetGameList_FilterByPegiRange_BothGamesIncluded()
    {
        using var dbx = CreateDbContext();
        var facade = CreateGameTitleFacade(dbx);

        var result = facade.GetGameList(new GameTitleListQueryModel
        {
            MinPegiRating = 16,
            MaxPegiRating = 18
        });

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void GetGameList_FilterByPegiRange_TooNarrow_ReturnsEmpty()
    {
        using var dbx = CreateDbContext();
        var facade = CreateGameTitleFacade(dbx);

        var result = facade.GetGameList(new GameTitleListQueryModel
        {
            MinPegiRating = 7,
            MaxPegiRating = 12
        });

        Assert.Empty(result);
    }


    
    [Fact]
    public void GetGameList_SortByName_Ascending_ReturnsAlphabeticOrder()
    {
        using var dbx = CreateDbContext();
        var facade = CreateGameTitleFacade(dbx);

        var result = facade.GetGameList(new GameTitleListQueryModel
        {
            SortBy = "name",
            SortDirection = SortDirection.Ascending
        });

        Assert.Equal("GTA V", result[0].Name);
        Assert.Equal("Half-Life 2", result[1].Name);
    }

    [Fact]
    public void GetGameList_SortByName_Descending_ReturnsReverseAlphabeticOrder()
    {
        using var dbx = CreateDbContext();
        var facade = CreateGameTitleFacade(dbx);

        var result = facade.GetGameList(new GameTitleListQueryModel
        {
            SortBy = "name",
            SortDirection = SortDirection.Descending
        });

        Assert.Equal("Half-Life 2", result[0].Name);
        Assert.Equal("GTA V", result[1].Name);
    }

    [Fact]
    public void GetGameList_SortByCategory_Ascending()
    {
        using var dbx = CreateDbContext();
        var facade = CreateGameTitleFacade(dbx);

        var result = facade.GetGameList(new GameTitleListQueryModel
        {
            SortBy = "category",
            SortDirection = SortDirection.Ascending
        });

        Assert.Equal("GTA V", result[0].Name);
        Assert.Equal("Half-Life 2", result[1].Name);
    }

    [Fact]
    public void GetGameList_SortByPegi_Ascending_LowestFirst()
    {
        using var dbx = CreateDbContext();
        var facade = CreateGameTitleFacade(dbx);

        var result = facade.GetGameList(new GameTitleListQueryModel
        {
            SortBy = "pegi",
            SortDirection = SortDirection.Ascending
        });

        Assert.Equal("Half-Life 2", result[0].Name);
        Assert.Equal("GTA V", result[1].Name);
    }

    [Fact]
    public void GetGameList_SortByPegi_Descending_HighestFirst()
    {
        using var dbx = CreateDbContext();
        var facade = CreateGameTitleFacade(dbx);

        var result = facade.GetGameList(new GameTitleListQueryModel
        {
            SortBy = "pegi",
            SortDirection = SortDirection.Descending
        });

        Assert.Equal("GTA V", result[0].Name);
        Assert.Equal("Half-Life 2", result[1].Name);
    }

    [Fact]
    public void GetGameList_SortByStudio_Ascending_AlphabeticByStudioName()
    {
        using var dbx = CreateDbContext();
        var facade = CreateGameTitleFacade(dbx);

        var result = facade.GetGameList(new GameTitleListQueryModel
        {
            SortBy = "studio",
            SortDirection = SortDirection.Ascending
        });

        Assert.Equal("GTA V", result[0].Name);
        Assert.Equal("Half-Life 2", result[1].Name);
    }


    
    [Fact]
    public void GetGameList_CategoryAndMinPegi_CombinedFiltersApplied()
    {
        using var dbx = CreateDbContext();
        var facade = CreateGameTitleFacade(dbx);

        var result = facade.GetGameList(new GameTitleListQueryModel
        {
            Category = "Action",
            MinPegiRating = 18
        });

        Assert.Single(result);
        Assert.Equal("GTA V", result[0].Name);
    }

    [Fact]
    public void GetGameList_StudioIdAndCategory_NoMatch_ReturnsEmpty()
    {
        using var dbx = CreateDbContext();
        var facade = CreateGameTitleFacade(dbx);

        var result = facade.GetGameList(new GameTitleListQueryModel
        {
            StudioId = GameLauncherSeeds.StudioValveId,
            Category = "Action"
        });

        Assert.Empty(result);
    }
    
    [Fact]
    public void GetGameList_FilterByStudioName_ReturnsFilteredGames()
    {
        using var dbx = CreateDbContext();
        var facade = CreateGameTitleFacade(dbx);
    
        var studioName = "Valve"; 
    
        var query = new GameTitleListQueryModel { StudioName = studioName };

        var result = facade.GetGameList(query);

        Assert.NotEmpty(result);
        Assert.All(result, game => Assert.Contains(studioName, game.StudioName, StringComparison.OrdinalIgnoreCase));
    }
}
