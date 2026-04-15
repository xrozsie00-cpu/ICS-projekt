using GameLauncher.DAL.Entities;
using GameLauncher.DAL.Repositories;
using Xunit.Abstractions;

namespace GameLauncher.DAL.Tests;

public class RepositoryTests : DbContextTestsBase
{
    public RepositoryTests(ITestOutputHelper output) : base(output)
    {
    }

    [Fact]
    public async Task UserRepository_Get_IncludesLibraries()
    {
        var userId = Guid.NewGuid();
        var libraryId = Guid.NewGuid();

        await using (var dbx = CreateContext())
        {
            var user = new UserEntity
            {
                Id = userId,
                Username = "player-one",
                Email = "player-one@example.com"
            };

            var library = new LibraryEntity
            {
                Id = libraryId,
                Name = "Favorites",
                UserId = userId,
                Owner = user
            };

            dbx.Users.Add(user);
            dbx.Libraries.Add(library);
            await dbx.SaveChangesAsync();
        }

        await using (var dbx = CreateContext())
        {
            var repository = new UserRepository(dbx);

            var user = repository.Get().Single(entity => entity.Id == userId);

            Assert.Single(user.Libraries);
            Assert.Equal("Favorites", user.Libraries.Single().Name);
        }
    }

    [Fact]
    public async Task GameTitleRepository_Get_IncludesStudio()
    {
        var studioId = Guid.NewGuid();
        var gameId = Guid.NewGuid();

        await using (var dbx = CreateContext())
        {
            var studio = new StudioEntity
            {
                Id = studioId,
                Name = "CD Studio"
            };

            var game = new GameTitleEntity
            {
                Id = gameId,
                Name = "Galaxy Quest",
                StudioId = studioId,
                Studio = studio
            };

            dbx.Studios.Add(studio);
            dbx.GameTitles.Add(game);
            await dbx.SaveChangesAsync();
        }

        await using (var dbx = CreateContext())
        {
            var repository = new GameTitleRepository(dbx);

            var game = repository.Get().Single(entity => entity.Id == gameId);

            Assert.NotNull(game.Studio);
            Assert.Equal("CD Studio", game.Studio!.Name);
        }
    }

    [Fact]
    public async Task LibraryRepository_Get_IncludesOwnerAndGames()
    {
        var userId = Guid.NewGuid();
        var libraryId = Guid.NewGuid();
        var gameId = Guid.NewGuid();
        var linkId = Guid.NewGuid();

        await using (var dbx = CreateContext())
        {
            var user = new UserEntity
            {
                Id = userId,
                Username = "collector",
                Email = "collector@example.com"
            };

            var library = new LibraryEntity
            {
                Id = libraryId,
                Name = "Weekend",
                UserId = userId,
                Owner = user
            };

            var game = new GameTitleEntity
            {
                Id = gameId,
                Name = "Speed Run"
            };

            var link = new LibraryGameTitleEntity
            {
                Id = linkId,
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
            dbx.LibraryGameTitles.Add(link);
            await dbx.SaveChangesAsync();
        }

        await using (var dbx = CreateContext())
        {
            var repository = new LibraryRepository(dbx);

            var library = repository.Get().Single(entity => entity.Id == libraryId);

            Assert.NotNull(library.Owner);
            Assert.Equal("collector", library.Owner!.Username);
            Assert.Single(library.LibraryGameTitles);
            Assert.Equal("Speed Run", library.LibraryGameTitles.Single().GameTitle.Name);
        }
    }
}
