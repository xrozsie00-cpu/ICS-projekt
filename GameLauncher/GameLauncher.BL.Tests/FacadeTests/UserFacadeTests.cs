using GameLauncher.BL.Models;
using GameLauncher.BL.Tests.Seeds;
using Xunit;
using Xunit.Abstractions;

namespace GameLauncher.BL.Tests.FacadeTests;

public class UserFacadeTests : FacadeTestsBase
{
    public UserFacadeTests(ITestOutputHelper output) : base(output) { }

    // ── GetUserList ───────────────────────────────────────────────────────────

    [Fact]
    public void GetUserList_ReturnsAllSeededUsers()
    {
        using var dbx = CreateDbContext();
        var facade = CreateUserFacade(dbx);

        var list = facade.GetUserList();

        Assert.Equal(2, list.Count);
    }

    [Fact]
    public void GetUserList_ContainsAliceAndBob()
    {
        using var dbx = CreateDbContext();
        var facade = CreateUserFacade(dbx);

        var list = facade.GetUserList();

        Assert.Contains(list, u => u.Username == "alice");
        Assert.Contains(list, u => u.Username == "bob");
    }

    // ── GetUserDetail ─────────────────────────────────────────────────────────

    [Fact]
    public void GetUserDetail_ExistingId_ReturnsDetailWithLibraries()
    {
        using var dbx = CreateDbContext();
        var facade = CreateUserFacade(dbx);

        var detail = facade.GetUserDetail(GameLauncherSeeds.UserAliceId);

        Assert.NotNull(detail);
        Assert.Equal("alice", detail!.Username);
        Assert.Equal("alice@example.com", detail.Email);
        Assert.Equal("Alice", detail.FirstName);
        Assert.Equal("Smith", detail.LastName);
        Assert.Single(detail.Libraries);
        Assert.Equal("Alice's Main Library", detail.Libraries[0].Name);
    }

    [Fact]
    public void GetUserDetail_NonExistingId_ReturnsNull()
    {
        using var dbx = CreateDbContext();
        var facade = CreateUserFacade(dbx);

        var detail = facade.GetUserDetail(Guid.NewGuid());

        Assert.Null(detail);
    }

    // ── Create ────────────────────────────────────────────────────────────────

    [Fact]
    public void Create_NewUser_PersistedWithEmptyLibraries()
    {
        using var dbx = CreateDbContext();
        var facade = CreateUserFacade(dbx);

        var model = new UserDetailModel
        {
            Id = Guid.Empty,
            Username = "charlie",
            Email = "charlie@example.com",
            FirstName = "Charlie",
            LastName = "Brown"
        };

        var created = facade.Create(model);

        Assert.NotEqual(Guid.Empty, created.Id);
        Assert.Equal("charlie", created.Username);
        Assert.Equal("charlie@example.com", created.Email);
        Assert.Empty(created.Libraries);

        using var verify = CreateDbContext();
        Assert.True(verify.Users.Any(u => u.Id == created.Id));
    }

    // ── Update ────────────────────────────────────────────────────────────────

    [Fact]
    public void Update_ExistingUser_ChangesArePersisted()
    {
        using var dbx = CreateDbContext();
        var facade = CreateUserFacade(dbx);

        var updated = facade.Update(new UserDetailModel
        {
            Id = GameLauncherSeeds.UserAliceId,
            Username = "alice_updated",
            Email = "alice_new@example.com",
            FirstName = "Alicia",
            LastName = "Smith"
        });

        Assert.Equal("alice_updated", updated.Username);
        Assert.Equal("alice_new@example.com", updated.Email);
        Assert.Equal("Alicia", updated.FirstName);

        using var verify = CreateDbContext();
        var fromDb = verify.Users.Find(GameLauncherSeeds.UserAliceId);
        Assert.Equal("alice_updated", fromDb!.Username);
    }

    [Fact]
    public void Update_PreservesUserLibraries()
    {
        using var dbx = CreateDbContext();
        var facade = CreateUserFacade(dbx);

        facade.Update(new UserDetailModel
        {
            Id = GameLauncherSeeds.UserAliceId,
            Username = "alice_v2",
            Email = "alice@example.com"
        });

        using var dbx2 = CreateDbContext();
        var detail = CreateUserFacade(dbx2).GetUserDetail(GameLauncherSeeds.UserAliceId);
        Assert.NotNull(detail);
        Assert.Single(detail!.Libraries);
    }

    [Fact]
    public void Update_NonExistingUser_ThrowsInvalidOperationException()
    {
        using var dbx = CreateDbContext();
        var facade = CreateUserFacade(dbx);

        Assert.Throws<InvalidOperationException>(() =>
            facade.Update(new UserDetailModel
            {
                Id = Guid.NewGuid(),
                Username = "ghost",
                Email = "ghost@example.com"
            }));
    }

    // ── Delete ────────────────────────────────────────────────────────────────

    [Fact]
    public void Delete_ExistingUser_RemovedFromDatabase()
    {
        using var dbx = CreateDbContext();
        var facade = CreateUserFacade(dbx);

        facade.Delete(GameLauncherSeeds.UserBobId);

        using var verify = CreateDbContext();
        Assert.False(verify.Users.Any(u => u.Id == GameLauncherSeeds.UserBobId));
    }

    [Fact]
    public void Delete_User_CascadesLibraryDeletion()
    {
        using var dbx = CreateDbContext();
        var facade = CreateUserFacade(dbx);

        facade.Delete(GameLauncherSeeds.UserBobId);

        using var verify = CreateDbContext();

        Assert.False(verify.Libraries.Any(l => l.Id == GameLauncherSeeds.LibraryBobFavesId));
    }

    [Fact]
    public void Delete_NonExistingId_ThrowsInvalidOperationException()
    {
        using var dbx = CreateDbContext();
        var facade = CreateUserFacade(dbx);

        Assert.Throws<InvalidOperationException>(() => facade.Delete(Guid.NewGuid()));
    }

    // ── Edge cases ────────────────────────────────────────────────────────────────

    [Fact]
    public void User_GetDetail_WithMultipleLibraries_AllLibrariesReturned()
    {
        using var dbx = CreateDbContext();
        var libFacade = CreateLibraryFacade(dbx);

        libFacade.Create(new LibraryDetailModel
        {
            Id = Guid.Empty,
            Name = "Alice's Wishlist",
            UserId = GameLauncherSeeds.UserAliceId
        });

        using var dbx2 = CreateDbContext();
        var detail = CreateUserFacade(dbx2).GetUserDetail(GameLauncherSeeds.UserAliceId);

        Assert.NotNull(detail);
        Assert.Equal(2, detail!.Libraries.Count);
    }

    [Fact]
    public void User_Delete_WithNoLibraries_Succeeds()
    {
        using var dbx = CreateDbContext();
        var userFacade = CreateUserFacade(dbx);

        var created = userFacade.Create(new UserDetailModel
        {
            Id = Guid.Empty,
            Username = "lonely",
            Email = "lonely@example.com"
        });

        using var dbx2 = CreateDbContext();
        CreateUserFacade(dbx2).Delete(created.Id);

        using var verify = CreateDbContext();
        Assert.False(verify.Users.Any(u => u.Id == created.Id));
    }

    [Fact]
    public void User_Delete_CascadesLibraryAndJoinEntries_ButPreservesGames()
    {
        using var dbx = CreateDbContext();
        CreateUserFacade(dbx).Delete(GameLauncherSeeds.UserBobId);

        using var verify = CreateDbContext();
        Assert.False(verify.Libraries.Any(l => l.UserId == GameLauncherSeeds.UserBobId));
        Assert.False(verify.LibraryGameTitles.Any(j => j.LibraryId == GameLauncherSeeds.LibraryBobFavesId));
        Assert.True(verify.GameTitles.Any(g => g.Id == GameLauncherSeeds.GameGtaId));
    }

    [Fact]
    public void User_GetUserList_WhenNoUsersExist_ReturnsEmptyList()
    {
        using var dbx = CreateDbContext();
        var facade = CreateUserFacade(dbx);

        facade.Delete(GameLauncherSeeds.UserAliceId);
        facade.Delete(GameLauncherSeeds.UserBobId);

        using var dbx2 = CreateDbContext();
        var list = CreateUserFacade(dbx2).GetUserList();

        Assert.Empty(list);
    }
}