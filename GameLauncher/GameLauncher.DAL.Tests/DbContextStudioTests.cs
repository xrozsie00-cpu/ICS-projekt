using Microsoft.EntityFrameworkCore;
using Xunit.Abstractions;
using GameLauncher.DAL.Entities;

namespace GameLauncher.DAL.Tests;

public class DbContextStudioTests : DbContextTestsBase
{
    public DbContextStudioTests(ITestOutputHelper output) : base(output) { }

    [Fact]
    public async Task AddNew_Studio_Persisted()
    {
        var id = Guid.NewGuid();

        await using (var dbx = CreateContext())
        {
            var studio = new StudioEntity { Id = id, Name = "NewStudio", Country = "US" };
            dbx.Studios.Add(studio);
            await dbx.SaveChangesAsync();
        }

        await using (var verify = CreateContext())
        {
            var persisted = await verify.Studios.FindAsync(id);
            Assert.NotNull(persisted);
            Assert.Equal("NewStudio", persisted!.Name);
            Assert.Equal("US", persisted.Country);
        }
    }

    [Fact]
    public async Task Studio_With_GameReferences_Persisted()
    {
        var studioId = Guid.NewGuid();
        var gameId = Guid.NewGuid();

        await using (var dbx = CreateContext())
        {
            var studio = new StudioEntity { Id = studioId, Name = "StudioX", Country = "DE" };
            var game = new GameTitleEntity { Id = gameId, Name = "StudioTitle", StudioId = studioId, Studio = studio };
            studio.Games.Add(game);

            dbx.Studios.Add(studio);
            dbx.GameTitles.Add(game);
            await dbx.SaveChangesAsync();
        }

        await using (var verify = CreateContext())
        {
            var game = await verify.GameTitles.Include(g => g.Studio).SingleAsync(g => g.Id == gameId);
            Assert.NotNull(game.Studio);
            Assert.Equal("StudioX", game.Studio!.Name);
            Assert.Equal("DE", game.Studio.Country);
        }
    }

    [Fact]
    public async Task Update_Studio_PersistsChanges()
    {
        var id = Guid.NewGuid();

        await using (var dbx = CreateContext())
        {
            dbx.Studios.Add(new StudioEntity { Id = id, Name = "Before", Country = "ZZ" });
            await dbx.SaveChangesAsync();
        }

        await using (var dbx = CreateContext())
        {
            var s = await dbx.Studios.FindAsync(id);
            s!.Name = "After";
            s.Country = "US";
            await dbx.SaveChangesAsync();
        }

        await using (var verify = CreateContext())
        {
            var s = await verify.Studios.FindAsync(id);
            Assert.Equal("After", s!.Name);
            Assert.Equal("US", s.Country);
        }
    }

    [Fact]
    public async Task Delete_Studio_RemovedButGamesUnchanged()
    {
        var studioId = Guid.NewGuid();
        var gameId = Guid.NewGuid();

        await using (var dbx = CreateContext())
        {
            var studio = new StudioEntity { Id = studioId, Name = "ToDelete", Country = "FR" };
            var game = new GameTitleEntity { Id = gameId, Name = "G1", StudioId = studioId, Studio = studio };
            studio.Games.Add(game);

            dbx.Studios.Add(studio);
            dbx.GameTitles.Add(game);
            await dbx.SaveChangesAsync();
        }

        await using (var dbx = CreateContext())
        {
            var s = await dbx.Studios.Include(s => s.Games).SingleAsync(s => s.Id == studioId);
            dbx.Studios.Remove(s);
            await dbx.SaveChangesAsync();
        }

        await using (var verify = CreateContext())
        {
            var studioExists = await verify.Studios.AnyAsync(s => s.Id == studioId);
            var gameExists = await verify.GameTitles.AnyAsync(g => g.Id == gameId);
            Assert.False(studioExists);
            Assert.True(gameExists); // game entity remains unless cascade delete configured
        }
    }
}