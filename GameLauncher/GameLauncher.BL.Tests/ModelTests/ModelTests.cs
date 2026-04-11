using GameLauncher.BL.Models;

namespace GameLauncher.BL.Tests.ModelTests;

public class ModelTests
{
    [Fact]
    public void GameTitleDetailModel_RecordEquality_SameValues_AreEqual()
    {
        var id = Guid.NewGuid();
        var a = new GameTitleDetailModel { Id = id, Name = "GTA V" };
        var b = new GameTitleDetailModel { Id = id, Name = "GTA V" };

        Assert.Equal(a, b);
    }

    [Fact]
    public void GameTitleDetailModel_RecordEquality_DifferentName_AreNotEqual()
    {
        var id = Guid.NewGuid();
        var a = new GameTitleDetailModel { Id = id, Name = "GTA V" };
        var b = new GameTitleDetailModel { Id = id, Name = "GTA VI" };

        Assert.NotEqual(a, b);
    }

    [Fact]
    public void LibraryDetailModel_DefaultGamesCollection_IsEmpty()
    {
        var model = new LibraryDetailModel { Id = Guid.NewGuid(), Name = "Lib", UserId = Guid.NewGuid() };

        Assert.NotNull(model.Games);
        Assert.Empty(model.Games);
    }

    [Fact]
    public void UserDetailModel_DefaultLibrariesCollection_IsEmpty()
    {
        var model = new UserDetailModel { Id = Guid.NewGuid(), Username = "alice", Email = "a@b.com" };

        Assert.NotNull(model.Libraries);
        Assert.Empty(model.Libraries);
    }
}