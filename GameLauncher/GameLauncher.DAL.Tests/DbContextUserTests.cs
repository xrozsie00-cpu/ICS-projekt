using Microsoft.EntityFrameworkCore;
using Xunit.Abstractions;
using GameLauncher.DAL.Entities;

namespace GameLauncher.DAL.Tests;

public class DbContextUserTests : DbContextTestsBase
{
    public DbContextUserTests(ITestOutputHelper output) : base(output) { }

    [Fact]
    public async Task AddNew_UserWithoutLibrary_Persisted()
    {
        // Arrange
        var userId = Guid.NewGuid();

        // Act
        await using (var dbx = CreateContext())
        {
            var user = new UserEntity
            {
                Id = userId,
                Username = "solo",
                Email = "solo@example.com",
                FirstName = "Solo",
                LastName = "User"
            };

            dbx.Users.Add(user);
            await dbx.SaveChangesAsync();
        }

        // Assert
        await using (var verify = CreateContext())
        {
            var persisted = await verify.Users
                .Include(u => u.Libraries)
                .SingleAsync(u => u.Id == userId);

            Assert.Equal("solo", persisted.Username);
            Assert.Empty(persisted.Libraries);
        }
    }

    [Fact]
    public async Task AddNew_UserWithLibrary_Persisted()
    {
        var userId = Guid.NewGuid();
        var libId = Guid.NewGuid();

        await using (var dbx = CreateContext())
        {
            var user = new UserEntity { Id = userId, Username = "u1", Email = "u1@example.com", FirstName = "F", LastName = "L" };
            var library = new LibraryEntity { Id = libId, Name = "MainLib", UserId = userId, Owner = user };
            user.Libraries.Add(library);

            dbx.Users.Add(user);
            await dbx.SaveChangesAsync();
        }

        await using (var verify = CreateContext())
        {
            var persisted = await verify.Users.Include(u => u.Libraries).SingleAsync(u => u.Id == userId);
            Assert.Equal("u1", persisted.Username);
            Assert.Single(persisted.Libraries);
            Assert.Equal("MainLib", persisted.Libraries.First().Name);
        }
    }

    [Fact]
    public async Task GetAll_Users_ContainsCreatedUser()
    {
        var userId = Guid.NewGuid();

        await using (var dbx = CreateContext())
        {
            dbx.Users.Add(new UserEntity { Id = userId, Username = "listme", Email = "listme@example.com" });
            await dbx.SaveChangesAsync();
        }

        await using (var verify = CreateContext())
        {
            var users = await verify.Users.ToListAsync();
            Assert.Contains(users, u => u.Id == userId && u.Username == "listme");
        }
    }

    [Fact]
    public async Task GetById_User()
    {
        var userId = Guid.NewGuid();

        await using (var dbx = CreateContext())
        {
            dbx.Users.Add(new UserEntity { Id = userId, Username = "byid", Email = "byid@example.com" });
            await dbx.SaveChangesAsync();
        }

        await using (var verify = CreateContext())
        {
            var user = await verify.Users.SingleAsync(u => u.Id == userId);
            Assert.Equal("byid", user.Username);
            Assert.Equal("byid@example.com", user.Email);
        }
    }

    [Fact]
    public async Task UpdateUser_Persisted()
    {
        var userId = Guid.NewGuid();

        await using (var dbx = CreateContext())
        {
            dbx.Users.Add(new UserEntity { Id = userId, Username = "orig", Email = "a@b.com" });
            await dbx.SaveChangesAsync();
        }

        await using (var dbx = CreateContext())
        {
            var u = await dbx.Users.FindAsync(userId);
            u!.Username = "changed";
            u.LastName = "Updated";
            await dbx.SaveChangesAsync();
        }

        await using (var verify = CreateContext())
        {
            var u = await verify.Users.FindAsync(userId);
            Assert.Equal("changed", u!.Username);
            Assert.Equal("Updated", u.LastName);
        }
    }

    [Fact]
    public async Task DeleteUser_Removes()
    {
        var userId = Guid.NewGuid();

        await using (var dbx = CreateContext())
        {
            dbx.Users.Add(new UserEntity { Id = userId, Username = "del", Email = "del@example.com" });
            await dbx.SaveChangesAsync();
        }

        await using (var dbx = CreateContext())
        {
            var u = await dbx.Users.FindAsync(userId);
            dbx.Users.Remove(u!);
            await dbx.SaveChangesAsync();
        }

        await using (var verify = CreateContext())
        {
            Assert.False(await verify.Users.AnyAsync(x => x.Id == userId));
        }
    }

    [Fact]
    public async Task DeleteById_User_Removed()
    {
        var userId = Guid.NewGuid();

        await using (var dbx = CreateContext())
        {
            dbx.Users.Add(new UserEntity { Id = userId, Username = "delbyid", Email = "delbyid@example.com" });
            await dbx.SaveChangesAsync();
        }

        await using (var dbx = CreateContext())
        {
            var toRemove = dbx.Users.Single(u => u.Id == userId);
            dbx.Remove(toRemove);
            await dbx.SaveChangesAsync();
        }

        await using (var verify = CreateContext())
        {
            Assert.False(await verify.Users.AnyAsync(x => x.Id == userId));
        }
    }
}