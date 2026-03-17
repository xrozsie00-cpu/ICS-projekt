using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Xunit;
using Xunit.Abstractions;
using GameLauncher.DAL.Entities;

namespace GameLauncher.DAL.Tests;

public class DbContextLibraryGameTitleEntityTests : DbContextTestsBase
{
    public DbContextLibraryGameTitleEntityTests(ITestOutputHelper output) : base(output) { }

    [Fact]
    public async Task AddLibraryGameTitle_PersistedAndQueryable()
    {
        var userId = Guid.NewGuid();
        var libraryId = Guid.NewGuid();
        var gameId = Guid.NewGuid();
        var linkId = Guid.NewGuid();

        await using (var dbx = CreateContext())
        {
            var user = new UserEntity { Id = userId, Username = "owner", Email = "owner@example.com" };
            var library = new LibraryEntity { Id = libraryId, Name = "MyLib", UserId = userId, Owner = user };
            var game = new GameTitleEntity { Id = gameId, Name = "SharedGame" };

            var link = new LibraryGameTitleEntity
            {
                Id = linkId,
                LibraryId = libraryId,
                GameTitleId = gameId,
                Library = library,
                GameTitle = game
            };

            // wire up navigation collections
            library.LibraryGameTitles.Add(link);
            game.LibraryGameTitles.Add(link);

            dbx.Users.Add(user);
            dbx.Libraries.Add(library);
            dbx.GameTitles.Add(game);
            dbx.Add(link);

            await dbx.SaveChangesAsync();
        }

        await using (var verify = CreateContext())
        {
            var persistedLink = await verify.Set<LibraryGameTitleEntity>()
                .Include(l => l.Library)
                .Include(l => l.GameTitle)
                .SingleAsync(l => l.Id == linkId);

            Assert.NotNull(persistedLink.Library);
            Assert.Equal("MyLib", persistedLink.Library!.Name);
            Assert.NotNull(persistedLink.GameTitle);
            Assert.Equal("SharedGame", persistedLink.GameTitle!.Name);
        }
    }

    [Fact]
    public async Task Library_HasGame_AccessibleThroughJoinEntity()
    {
        var userId = Guid.NewGuid();
        var libraryId = Guid.NewGuid();
        var gameId = Guid.NewGuid();

        await using (var dbx = CreateContext())
        {
            var user = new UserEntity { Id = userId, Username = "u1", Email = "u1@example.com" };
            var library = new LibraryEntity { Id = libraryId, Name = "LibA", UserId = userId, Owner = user };
            var game = new GameTitleEntity { Id = gameId, Name = "GameA" };

            var link = new LibraryGameTitleEntity
            {
                Id = Guid.NewGuid(),
                LibraryId = libraryId,
                GameTitleId = gameId,
                Library = library,
                GameTitle = game
            };

            library.LibraryGameTitles.Add(link);
            game.LibraryGameTitles.Add(link);

            dbx.Users.Add(user);
            dbx.Libraries.Add(library);
            dbx.GameTitles.Add(game);
            dbx.Add(link);

            await dbx.SaveChangesAsync();
        }

        await using (var verify = CreateContext())
        {
            var lib = await verify.Libraries
                .Include(l => l.LibraryGameTitles)
                    .ThenInclude(j => j.GameTitle)
                .SingleAsync(l => l.Id == libraryId);

            Assert.Contains(lib.LibraryGameTitles, j => j.GameTitle != null && j.GameTitle!.Id == gameId);
            Assert.Contains(lib.LibraryGameTitles.Select(j => j.GameTitle!.Name), name => name == "GameA");
        }
    }
}