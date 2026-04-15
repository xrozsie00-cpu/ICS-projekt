using GameLauncher.DAL.Entities;

namespace GameLauncher.BL.Tests.Seeds;

public static class GameLauncherSeeds
{
    // ── Studios ──────────────────────────────────────────────────────────────

    public static readonly Guid StudioRockstarId = Guid.Parse("11111111-0000-0000-0000-000000000001");
    public static readonly Guid StudioValveId = Guid.Parse("11111111-0000-0000-0000-000000000002");

    public static StudioEntity StudioRockstar() => new()
    {
        Id = StudioRockstarId,
        Name = "Rockstar Games",
        Description = "Open-world specialists",
        Country = "US"
    };

    public static StudioEntity StudioValve() => new()
    {
        Id = StudioValveId,
        Name = "Valve",
        Description = "Digital distribution giant",
        Country = "US"
    };

    // ── Users ────────────────────────────────────────────────────────────────

    public static readonly Guid UserAliceId = Guid.Parse("22222222-0000-0000-0000-000000000001");
    public static readonly Guid UserBobId = Guid.Parse("22222222-0000-0000-0000-000000000002");

    public static UserEntity UserAlice() => new()
    {
        Id = UserAliceId,
        Username = "alice",
        Email = "alice@example.com",
        FirstName = "Alice",
        LastName = "Smith"
    };

    public static UserEntity UserBob() => new()
    {
        Id = UserBobId,
        Username = "bob",
        Email = "bob@example.com",
        FirstName = "Bob",
        LastName = "Jones"
    };

    // ── Games ────────────────────────────────────────────────────────────────

    public static readonly Guid GameGtaId = Guid.Parse("33333333-0000-0000-0000-000000000001");
    public static readonly Guid GameHalfLifeId = Guid.Parse("33333333-0000-0000-0000-000000000002");

    public static GameTitleEntity GameGta() => new()
    {
        Id = GameGtaId,
        Name = "GTA V",
        Description = "Crime sandbox",
        PegiRating = 18,
        Category = "Action",
        StudioId = StudioRockstarId
    };

    public static GameTitleEntity GameHalfLife() => new()
    {
        Id = GameHalfLifeId,
        Name = "Half-Life 2",
        Description = "Iconic FPS",
        PegiRating = 16,
        Category = "Shooter",
        StudioId = StudioValveId
    };

    // ── Libraries ────────────────────────────────────────────────────────────

    public static readonly Guid LibraryAliceMainId = Guid.Parse("44444444-0000-0000-0000-000000000001");
    public static readonly Guid LibraryBobFavesId = Guid.Parse("44444444-0000-0000-0000-000000000002");

    public static LibraryEntity LibraryAliceMain() => new()
    {
        Id = LibraryAliceMainId,
        Name = "Alice's Main Library",
        UserId = UserAliceId
    };

    public static LibraryEntity LibraryBobFaves() => new()
    {
        Id = LibraryBobFavesId,
        Name = "Bob's Favourites",
        UserId = UserBobId
    };

    // ── Library–Game links ───────────────────────────────────────────────────

    public static readonly Guid LinkAliceGtaId = Guid.Parse("55555555-0000-0000-0000-000000000001");
    public static readonly Guid LinkAliceHalfLifeId = Guid.Parse("55555555-0000-0000-0000-000000000002");
    public static readonly Guid LinkBobGtaId = Guid.Parse("55555555-0000-0000-0000-000000000003");
}