using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Xunit;
using Xunit.Abstractions;
using GameLauncher.DAL.Entities;

namespace GameLauncher.DAL.Tests;

public class DbContextGameTitleTests : DbContextTestsBase
{
    public DbContextGameTitleTests(ITestOutputHelper output) : base(output) { }

    [Fact]
    public async Task AddNew_GameTitle_Persisted()
    {
        var id = Guid.NewGuid();

        await using (var dbx = CreateContext())
        {
            var game = new GameTitleEntity
            {
                Id = id,
                Name = "Chicken Dash",
                Description = "A silly chicken runner",
                PegiRating = 7,
                Category = "Arcade"
            };

            dbx.GameTitles.Add(game);
            await dbx.SaveChangesAsync();
        }

        await using (var verify = CreateContext())
        {
            var persisted = await verify.GameTitles.FindAsync(id);
            Assert.NotNull(persisted);
            Assert.Equal("Chicken Dash", persisted!.Name);
            Assert.Equal(7, persisted.PegiRating);
            Assert.Equal("Arcade", persisted.Category);
        }
    }

    [Fact]
    public async Task AddNew_GameTitle_WithStudio_Persisted()
    {
        var studioId = Guid.NewGuid();
        var gameId = Guid.NewGuid();

        await using (var dbx = CreateContext())
        {
            var studio = new StudioEntity { Id = studioId, Name = "Studio A", Country = "SE" };
            var game = new GameTitleEntity { Id = gameId, Name = "Studio Game", StudioId = studioId, Studio = studio };

            studio.Games.Add(game);

            dbx.Studios.Add(studio);
            dbx.GameTitles.Add(game);
            await dbx.SaveChangesAsync();
        }

        await using (var verify = CreateContext())
        {
            var persisted = await verify.GameTitles.Include(g => g.Studio).SingleAsync(g => g.Id == gameId);
            Assert.NotNull(persisted.Studio);
            Assert.Equal("Studio A", persisted.Studio!.Name);
            Assert.Equal("SE", persisted.Studio.Country);
        }
    }

    [Fact]
    public async Task GameTitle_CanBeInMultipleLibraries_ManyToMany_Persisted()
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

            var linkA = new LibraryGameTitleEntity
            {
                Id = Guid.NewGuid(),
                LibraryId = libA,
                GameTitleId = gameId,
                Library = libraryA,
                GameTitle = game
            };

            var linkB = new LibraryGameTitleEntity
            {
                Id = Guid.NewGuid(),
                LibraryId = libB,
                GameTitleId = gameId,
                Library = libraryB,
                GameTitle = game
            };

            libraryA.LibraryGameTitles.Add(linkA);
            libraryB.LibraryGameTitles.Add(linkB);
            game.LibraryGameTitles.Add(linkA);
            game.LibraryGameTitles.Add(linkB);

            dbx.Users.AddRange(user1, user2);
            dbx.Libraries.AddRange(libraryA, libraryB);
            dbx.GameTitles.Add(game);
            dbx.AddRange(linkA, linkB);
            await dbx.SaveChangesAsync();
        }

        await using (var verify = CreateContext())
        {
            var game = await verify.GameTitles
                .Include(g => g.LibraryGameTitles)
                    .ThenInclude(lg => lg.Library)
                .SingleAsync(g => g.Id == gameId);

            Assert.Equal(2, game.LibraryGameTitles.Count);
            Assert.Contains(game.LibraryGameTitles, j => j.Library != null && j.Library!.Name == "A");
            Assert.Contains(game.LibraryGameTitles, j => j.Library != null && j.Library!.Name == "B");
        }
    }

    [Fact]
    public async Task Update_GameTitle_PersistsChanges()
    {
        var id = Guid.NewGuid();

        await using (var dbx = CreateContext())
        {
            dbx.GameTitles.Add(new GameTitleEntity { Id = id, Name = "OldName", PegiRating = 3 });
            await dbx.SaveChangesAsync();
        }

        await using (var dbx = CreateContext())
        {
            var g = await dbx.GameTitles.FindAsync(id);
            g!.Name = "NewName";
            g.PegiRating = 18;
            await dbx.SaveChangesAsync();
        }

        await using (var verify = CreateContext())
        {
            var g = await verify.GameTitles.FindAsync(id);
            Assert.Equal("NewName", g!.Name);
            Assert.Equal(18, g.PegiRating);
        }
    }

    [Fact]
    public async Task Delete_GameTitle_Removed()
    {
        var id = Guid.NewGuid();

        await using (var dbx = CreateContext())
        {
            dbx.GameTitles.Add(new GameTitleEntity { Id = id, Name = "ToDelete" });
            await dbx.SaveChangesAsync();
        }

        await using (var dbx = CreateContext())
        {
            var g = await dbx.GameTitles.FindAsync(id);
            dbx.GameTitles.Remove(g!);
            await dbx.SaveChangesAsync();
        }

        await using (var verify = CreateContext())
        {
            var g = await verify.GameTitles.FindAsync(id);
            Assert.Null(g);
        }
    }
}