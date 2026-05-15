using GameLauncher.BL.Models;
using GameLauncher.BL.Models.QueryModels;
using GameLauncher.BL.Tests.FacadeTests;
using GameLauncher.BL.Tests.Seeds;
using Xunit.Abstractions;

namespace GameLauncher.BL.Tests.FacadeTests.FilterTests;

public class UserFacadeFilterTests : FacadeTestsBase
{
    public UserFacadeFilterTests(ITestOutputHelper output) : base(output) { }

    // ── No filter ─────────────────────────────────────────────────────────────

    [Fact]
    public void GetUserList_NoQuery_ReturnsAllUsers()
    {
        using var dbx = CreateDbContext();
        var facade = CreateUserFacade(dbx);

        var result = facade.GetUserList(new UserListQueryModel());

        Assert.Equal(2, result.Count);
    }

    // ── SearchText ────────────────────────────────────────────────────────────

    [Fact]
    public void GetUserList_SearchText_MatchesUsername()
    {
        using var dbx = CreateDbContext();
        var facade = CreateUserFacade(dbx);

        var result = facade.GetUserList(new UserListQueryModel { SearchText = "alice" });

        Assert.Single(result);
        Assert.Equal("alice", result[0].Username);
    }

    [Fact]
    public void GetUserList_SearchText_MatchesEmail()
    {
        using var dbx = CreateDbContext();
        var facade = CreateUserFacade(dbx);

        var result = facade.GetUserList(new UserListQueryModel { SearchText = "bob@example.com" });

        Assert.Single(result);
        Assert.Equal("bob", result[0].Username);
    }

    [Fact]
    public void GetUserList_SearchText_MatchesFirstName()
    {
        using var dbx = CreateDbContext();
        var facade = CreateUserFacade(dbx);

        var result = facade.GetUserList(new UserListQueryModel { SearchText = "Alice" });

        Assert.Single(result);
        Assert.Equal("alice", result[0].Username);
    }

    [Fact]
    public void GetUserList_SearchText_MatchesLastName()
    {
        using var dbx = CreateDbContext();
        var facade = CreateUserFacade(dbx);

        var result = facade.GetUserList(new UserListQueryModel { SearchText = "Jones" });

        Assert.Single(result);
        Assert.Equal("bob", result[0].Username);
    }

    [Fact]
    public void GetUserList_SearchText_PartialMatch_ReturnsMatchingUsers()
    {
        using var dbx = CreateDbContext();
        var facade = CreateUserFacade(dbx);

        var result = facade.GetUserList(new UserListQueryModel { SearchText = "example" });

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void GetUserList_SearchText_NoMatch_ReturnsEmpty()
    {
        using var dbx = CreateDbContext();
        var facade = CreateUserFacade(dbx);

        var result = facade.GetUserList(new UserListQueryModel { SearchText = "zzznomatch" });

        Assert.Empty(result);
    }

    [Fact]
    public void GetUserList_SearchText_Whitespace_TreatedAsNoFilter()
    {
        using var dbx = CreateDbContext();
        var facade = CreateUserFacade(dbx);

        var result = facade.GetUserList(new UserListQueryModel { SearchText = "   " });

        Assert.Equal(2, result.Count);
    }

    // ── EmailDomain filter ────────────────────────────────────────────────────

    [Fact]
    public void GetUserList_FilterByEmailDomain_ReturnsMatchingUsers()
    {
        using var dbx = CreateDbContext();
        var facade = CreateUserFacade(dbx);

        var result = facade.GetUserList(new UserListQueryModel { EmailDomain = "example.com" });

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void GetUserList_FilterByEmailDomain_WithAtPrefix_StillMatches()
    {
        using var dbx = CreateDbContext();
        var facade = CreateUserFacade(dbx);

        var result = facade.GetUserList(new UserListQueryModel { EmailDomain = "@example.com" });

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void GetUserList_FilterByEmailDomain_NoMatch_ReturnsEmpty()
    {
        using var dbx = CreateDbContext();
        var facade = CreateUserFacade(dbx);

        var result = facade.GetUserList(new UserListQueryModel { EmailDomain = "gmail.com" });

        Assert.Empty(result);
    }

    [Fact]
    public void GetUserList_FilterByEmailDomain_OnlyMatchesEndOfEmail()
    {
        using var dbx = CreateDbContext();
        var userFacade = CreateUserFacade(dbx);

        userFacade.Create(new UserDetailModel
        {
            Id = Guid.Empty,
            Username = "tricky",
            Email = "example.com.hacker@evil.org"
        });

        using var dbx2 = CreateDbContext();
        var result = CreateUserFacade(dbx2).GetUserList(new UserListQueryModel
        {
            EmailDomain = "example.com"
        });

        Assert.Equal(2, result.Count);
        Assert.DoesNotContain(result, u => u.Username == "tricky");
    }

    // ── Sorting ───────────────────────────────────────────────────────────────

    [Fact]
    public void GetUserList_SortByUsername_Ascending()
    {
        using var dbx = CreateDbContext();
        var facade = CreateUserFacade(dbx);

        var result = facade.GetUserList(new UserListQueryModel
        {
            SortBy = "username",
            SortDirection = SortDirection.Ascending
        });

        Assert.Equal("alice", result[0].Username);
        Assert.Equal("bob", result[1].Username);
    }

    [Fact]
    public void GetUserList_SortByUsername_Descending()
    {
        using var dbx = CreateDbContext();
        var facade = CreateUserFacade(dbx);

        var result = facade.GetUserList(new UserListQueryModel
        {
            SortBy = "username",
            SortDirection = SortDirection.Descending
        });

        Assert.Equal("bob", result[0].Username);
        Assert.Equal("alice", result[1].Username);
    }

    [Fact]
    public void GetUserList_SortByFirstName_Ascending()
    {
        using var dbx = CreateDbContext();
        var facade = CreateUserFacade(dbx);

        var result = facade.GetUserList(new UserListQueryModel
        {
            SortBy = "firstname",
            SortDirection = SortDirection.Ascending
        });

        Assert.Equal("alice", result[0].Username);
        Assert.Equal("bob", result[1].Username);
    }

    [Fact]
    public void GetUserList_SortByLastName_Ascending()
    {
        using var dbx = CreateDbContext();
        var facade = CreateUserFacade(dbx);

        var result = facade.GetUserList(new UserListQueryModel
        {
            SortBy = "lastname",
            SortDirection = SortDirection.Ascending
        });

        Assert.Equal("bob", result[0].Username);
        Assert.Equal("alice", result[1].Username);
    }

    [Fact]
    public void GetUserList_SortByEmail_Ascending()
    {
        using var dbx = CreateDbContext();
        var facade = CreateUserFacade(dbx);

        var result = facade.GetUserList(new UserListQueryModel
        {
            SortBy = "email",
            SortDirection = SortDirection.Ascending
        });

        Assert.Equal("alice", result[0].Username);
        Assert.Equal("bob", result[1].Username);
    }

    [Fact]
    public void GetUserList_SortByLibrariesCount_Descending_MostLibrariesFirst()
    {
        using var dbx = CreateDbContext();
        var libFacade = CreateLibraryFacade(dbx);

        libFacade.Create(new LibraryDetailModel
        {
            Id = Guid.Empty,
            Name = "Bob's Second Library",
            UserId = GameLauncherSeeds.UserBobId
        });

        using var dbx2 = CreateDbContext();
        var result = CreateUserFacade(dbx2).GetUserList(new UserListQueryModel
        {
            SortBy = "librariescount",
            SortDirection = SortDirection.Descending
        });

        Assert.Equal("bob", result[0].Username);
        Assert.Equal("alice", result[1].Username);
    }

    [Fact]
    public void GetUserList_UnknownSortBy_DefaultsToUsernameSort()
    {
        using var dbx = CreateDbContext();
        var facade = CreateUserFacade(dbx);

        var result = facade.GetUserList(new UserListQueryModel { SortBy = "unknown" });

        Assert.Equal("alice", result[0].Username);
        Assert.Equal("bob", result[1].Username);
    }

    // ── Combined filters ──────────────────────────────────────────────────────

    [Fact]
    public void GetUserList_SearchTextAndEmailDomain_Combined()
    {
        using var dbx = CreateDbContext();
        var facade = CreateUserFacade(dbx);

        var result = facade.GetUserList(new UserListQueryModel
        {
            SearchText = "alice",
            EmailDomain = "example.com"
        });

        Assert.Single(result);
        Assert.Equal("alice", result[0].Username);
    }
}