using Microsoft.EntityFrameworkCore;
using Xunit.Abstractions;
using GameLauncher.DAL.Entities;

namespace GameLauncher.DAL.Tests;

public class DbContextLibraryTests : DbContextTestsBase
{
    public DbContextLibraryTests(ITestOutputHelper output) : base(output) { }

    [Fact]
    public async Task CreateLibrary_WithOwner_Persists()
    {
        var userId = Guid.NewGuid();
        var libId = Guid.NewGuid();

        await using (var dbx = CreateContext())
        {
            var user = new UserEntity { Id = userId, Username = "owner", Email = "owner@example.com" };
            var lib = new LibraryEntity { Id = libId, Name = "Lib1", UserId = userId, Owner = user };
            user.Libraries.Add(lib);

            dbx.Users.Add(user);
            await dbx.SaveChangesAsync();
        }

        await using (var verify = CreateContext())
        {
            var lib = await verify.Libraries.Include(l => l.Owner).SingleAsync(l => l.Id == libId);
            Assert.Equal("Lib1", lib.Name);
            Assert.NotNull(lib.Owner);
            Assert.Equal("owner", lib.Owner!.Username);
        }
    }

    [Fact]
    public async Task CreateLibrary_WithGames_Persists()
    {
        var userId = Guid.NewGuid();
        var libId = Guid.NewGuid();
        var g1 = Guid.NewGuid();
        var g2 = Guid.NewGuid();

        await using (var dbx = CreateContext())
        {
            var user = new UserEntity { Id = userId, Username = "u", Email = "u@example.com" };
            var lib = new LibraryEntity { Id = libId, Name = "L", UserId = userId, Owner = user };
            var game1 = new GameTitleEntity { Id = g1, Name = "G1" };
            var game2 = new GameTitleEntity { Id = g2, Name = "G2" };
            var link1 = new LibraryGameTitleEntity { Library = lib, GameTitle = game1, LibraryId = libId, GameTitleId = g1 };
            var link2 = new LibraryGameTitleEntity { Library = lib, GameTitle = game2, LibraryId = libId, GameTitleId = g2 };
            lib.LibraryGameTitles.Add(link1);
            lib.LibraryGameTitles.Add(link2);
            game1.LibraryGameTitles.Add(link1);
            game2.LibraryGameTitles.Add(link2);
            user.Libraries.Add(lib);

            dbx.Users.Add(user);
            dbx.Libraries.Add(lib);
            dbx.GameTitles.AddRange(game1, game2);
            await dbx.SaveChangesAsync();
        }

        await using (var verify = CreateContext())
        {
            var lib = await verify.Libraries
                .Include(l => l.LibraryGameTitles).ThenInclude(lgt => lgt.GameTitle)
                .Include(l => l.Owner)
                .SingleAsync(l => l.Id == libId);

            Assert.Equal("L", lib.Name);
            Assert.NotNull(lib.Owner);
            Assert.Equal(2, lib.LibraryGameTitles.Count);
            Assert.Contains(lib.LibraryGameTitles, lg => lg.GameTitle.Name == "G1");
            Assert.Contains(lib.LibraryGameTitles, lg => lg.GameTitle.Name == "G2");
        }
    }

    [Fact]
    public async Task Library_CanContain_SameGameInMultipleLibraries()
    {
        var userA = Guid.NewGuid();
        var userB = Guid.NewGuid();
        var libA = Guid.NewGuid();
        var libB = Guid.NewGuid();
        var gameId = Guid.NewGuid();

        await using (var dbx = CreateContext())
        {
            var user1 = new UserEntity { Id = userA, Username = "a", Email = "a@example.com" };
            var user2 = new UserEntity { Id = userB, Username = "b", Email = "b@example.com" };
            var libraryA = new LibraryEntity { Id = libA, Name = "A", UserId = userA, Owner = user1 };
            var libraryB = new LibraryEntity { Id = libB, Name = "B", UserId = userB, Owner = user2 };
            var game = new GameTitleEntity { Id = gameId, Name = "SharedGame" };

            var linkA = new LibraryGameTitleEntity { Library = libraryA, GameTitle = game, LibraryId = libA, GameTitleId = gameId };
            var linkB = new LibraryGameTitleEntity { Library = libraryB, GameTitle = game, LibraryId = libB, GameTitleId = gameId };
            libraryA.LibraryGameTitles.Add(linkA);
            libraryB.LibraryGameTitles.Add(linkB);
            game.LibraryGameTitles.Add(linkA);
            game.LibraryGameTitles.Add(linkB);

            dbx.Users.AddRange(user1, user2);
            dbx.Libraries.AddRange(libraryA, libraryB);
            dbx.GameTitles.Add(game);
            await dbx.SaveChangesAsync();
        }

        await using (var verify = CreateContext())
        {
            var game = await verify.GameTitles.Include(g => g.LibraryGameTitles).ThenInclude(lgt => lgt.Library).SingleAsync(g => g.Id == gameId);
            Assert.Equal(2, game.LibraryGameTitles.Count);
            Assert.Contains(game.LibraryGameTitles, l => l.Library.Name == "A");
            Assert.Contains(game.LibraryGameTitles, l => l.Library.Name == "B");
        }
    }

    [Fact]
    public async Task UpdateLibrary_Name_Persists()
    {
        var userId = Guid.NewGuid();
        var libId = Guid.NewGuid();

        await using (var dbx = CreateContext())
        {
            var user = new UserEntity { Id = userId, Username = "up", Email = "up@example.com" };
            var lib = new LibraryEntity { Id = libId, Name = "Original", UserId = userId, Owner = user };
            user.Libraries.Add(lib);
            dbx.Users.Add(user);
            await dbx.SaveChangesAsync();
        }

        await using (var dbx = CreateContext())
        {
            var lib = await dbx.Libraries.FindAsync(libId);
            lib!.Name = "UpdatedName";
            await dbx.SaveChangesAsync();
        }

        await using (var verify = CreateContext())
        {
            var lib = await verify.Libraries.FindAsync(libId);
            Assert.Equal("UpdatedName", lib!.Name);
        }
    }

    [Fact]
    public async Task DeleteLibrary_DoesNotDelete_GameEntities()
    {
        var userId = Guid.NewGuid();
        var libId = Guid.NewGuid();
        var gameId = Guid.NewGuid();

        await using (var dbx = CreateContext())
        {
            var user = new UserEntity { Id = userId, Username = "owner", Email = "o@example.com" };
            var lib = new LibraryEntity { Id = libId, Name = "LibX", UserId = userId, Owner = user };
            var game = new GameTitleEntity { Id = gameId, Name = "GameToKeep" };
            var link = new LibraryGameTitleEntity { Library = lib, GameTitle = game, LibraryId = libId, GameTitleId = gameId };
            lib.LibraryGameTitles.Add(link);
            game.LibraryGameTitles.Add(link);
            dbx.Users.Add(user);
            dbx.Libraries.Add(lib);
            dbx.GameTitles.Add(game);
            await dbx.SaveChangesAsync();
        }

        await using (var dbx = CreateContext())
        {
            var lib = await dbx.Libraries.Include(l => l.LibraryGameTitles).ThenInclude(lgt => lgt.GameTitle).SingleAsync(l => l.Id == libId);
            dbx.Libraries.Remove(lib);
            await dbx.SaveChangesAsync();
        }

        await using (var verify = CreateContext())
        {
            var game = await verify.GameTitles.FindAsync(gameId);
            Assert.NotNull(game); // game entity itself still exists
            var libExists = await verify.Libraries.AnyAsync(l => l.Id == libId);
            Assert.False(libExists);
        }
    }

    [Fact]
    public async Task RemoveGameFromLibrary_UpdatesJoinTable()
    {
        var userId = Guid.NewGuid();
        var libId = Guid.NewGuid();
        var gameId = Guid.NewGuid();

        await using (var dbx = CreateContext())
        {
            var user = new UserEntity { Id = userId, Username = "u", Email = "u@example.com" };
            var lib = new LibraryEntity { Id = libId, Name = "L", UserId = userId, Owner = user };
            var game = new GameTitleEntity { Id = gameId, Name = "G" };
            var link = new LibraryGameTitleEntity { Library = lib, GameTitle = game, LibraryId = libId, GameTitleId = gameId };
            lib.LibraryGameTitles.Add(link);
            game.LibraryGameTitles.Add(link);
            dbx.Users.Add(user);
            dbx.Libraries.Add(lib);
            dbx.GameTitles.Add(game);
            await dbx.SaveChangesAsync();
        }

        await using (var dbx = CreateContext())
        {
            var lib = await dbx.Libraries.Include(l => l.LibraryGameTitles).ThenInclude(lgt => lgt.GameTitle).SingleAsync(l => l.Id == libId);
            var link = lib.LibraryGameTitles.First();
            // remove join entity from both sides
            lib.LibraryGameTitles.Remove(link);
            link.GameTitle.LibraryGameTitles.Remove(link);
            await dbx.SaveChangesAsync();
        }

        await using (var verify = CreateContext())
        {
            var lib = await verify.Libraries.Include(l => l.LibraryGameTitles).ThenInclude(lgt => lgt.GameTitle).SingleAsync(l => l.Id == libId);
            Assert.Empty(lib.LibraryGameTitles);
        }
    }
}