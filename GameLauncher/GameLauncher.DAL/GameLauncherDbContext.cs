using Microsoft.EntityFrameworkCore;
using GameLauncher.DAL.Entities;

namespace GameLauncher.DAL;

public class GameLauncherDbContext : DbContext
{
    private static readonly Guid StudioValveId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid StudioCdProjektId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private static readonly Guid StudioSupergiantId = Guid.Parse("12121212-1212-1212-1212-121212121212");
    private static readonly Guid StudioMojangId = Guid.Parse("34343434-3434-3434-3434-343434343434");

    private static readonly Guid UserAliceId = Guid.Parse("33333333-3333-3333-3333-333333333333");
    private static readonly Guid UserBobId = Guid.Parse("44444444-4444-4444-4444-444444444444");
    private static readonly Guid UserClaraId = Guid.Parse("56565656-5656-5656-5656-565656565656");
    private static readonly Guid UserDavidId = Guid.Parse("78787878-7878-7878-7878-787878787878");

    private static readonly Guid LibraryAliceMainId = Guid.Parse("55555555-5555-5555-5555-555555555555");
    private static readonly Guid LibraryAliceIndieId = Guid.Parse("66666666-6666-6666-6666-666666666666");
    private static readonly Guid LibraryBobMainId = Guid.Parse("77777777-7777-7777-7777-777777777777");
    private static readonly Guid LibraryClaraMainId = Guid.Parse("90909090-9090-9090-9090-909090909090");
    private static readonly Guid LibraryDavidMainId = Guid.Parse("abababab-abab-abab-abab-abababababab");
    private static readonly Guid LibraryDavidCoopId = Guid.Parse("cdcdcdcd-cdcd-cdcd-cdcd-cdcdcdcdcdcd");

    private static readonly Guid GameHalfLifeId = Guid.Parse("88888888-8888-8888-8888-888888888888");
    private static readonly Guid GamePortal2Id = Guid.Parse("99999999-9999-9999-9999-999999999999");
    private static readonly Guid GameWitcher3Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
    private static readonly Guid GameMinecraftId = Guid.Parse("10101010-1010-1010-1010-101010101010");
    private static readonly Guid GameBastionId = Guid.Parse("13131313-1313-1313-1313-131313131313");
    private static readonly Guid GameHadesId = Guid.Parse("efefefef-efef-efef-efef-efefefefefef");

    private static readonly Guid LinkAliceHalfLifeId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
    private static readonly Guid LinkAlicePortalId = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc");
    private static readonly Guid LinkBobWitcherId = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd");
    private static readonly Guid LinkIndiePortalId = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee");
    private static readonly Guid LinkClaraHadesId = Guid.Parse("14141414-1414-1414-1414-141414141414");
    private static readonly Guid LinkClaraBastionId = Guid.Parse("15151515-1515-1515-1515-151515151515");
    private static readonly Guid LinkDavidMinecraftId = Guid.Parse("16161616-1616-1616-1616-161616161616");
    private static readonly Guid LinkDavidPortalId = Guid.Parse("17171717-1717-1717-1717-171717171717");
    private static readonly Guid LinkDavidHadesId = Guid.Parse("18181818-1818-1818-1818-181818181818");

    public GameLauncherDbContext(DbContextOptions<GameLauncherDbContext> options)
        : base(options)
    {
    }

    public DbSet<GameTitleEntity> GameTitles { get; set; } = null!;
    public DbSet<UserEntity> Users { get; set; } = null!;
    public DbSet<LibraryEntity> Libraries { get; set; } = null!;
    public DbSet<StudioEntity> Studios { get; set; } = null!;
    public DbSet<LibraryGameTitleEntity> LibraryGameTitles { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<GameTitleEntity>()
            .HasOne(gameTitle => gameTitle.Studio)
            .WithMany(studio => studio.Games)
            .HasForeignKey(gameTitle => gameTitle.StudioId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<LibraryEntity>()
            .HasOne(library => library.Owner)
            .WithMany(user => user.Libraries)
            .HasForeignKey(library => library.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<LibraryGameTitleEntity>()
            .HasOne(link => link.Library)
            .WithMany(library => library.LibraryGameTitles)
            .HasForeignKey(link => link.LibraryId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<LibraryGameTitleEntity>()
            .HasOne(link => link.GameTitle)
            .WithMany(gameTitle => gameTitle.LibraryGameTitles)
            .HasForeignKey(link => link.GameTitleId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<LibraryGameTitleEntity>()
            .HasIndex(link => new { link.LibraryId, link.GameTitleId })
            .IsUnique();

        modelBuilder.Entity<StudioEntity>().HasData(
            new StudioEntity
            {
                Id = StudioValveId,
                Name = "Valve",
                Description = "American game studio behind Half-Life and Portal.",
                Country = "USA"
            },
            new StudioEntity
            {
                Id = StudioCdProjektId,
                Name = "CD Projekt Red",
                Description = "Polish game studio known for story-driven RPGs.",
                Country = "Poland"
            },
            new StudioEntity
            {
                Id = StudioSupergiantId,
                Name = "Supergiant Games",
                Description = "Independent studio known for stylized action games.",
                Country = "USA"
            },
            new StudioEntity
            {
                Id = StudioMojangId,
                Name = "Mojang Studios",
                Description = "Swedish studio behind the sandbox hit Minecraft.",
                Country = "Sweden"
            });

        modelBuilder.Entity<UserEntity>().HasData(
            new UserEntity
            {
                Id = UserAliceId,
                FirstName = "Alice",
                LastName = "Novak",
                Username = "alice.n",
                Email = "alice.novak@example.com"
            },
            new UserEntity
            {
                Id = UserBobId,
                FirstName = "Bob",
                LastName = "Svoboda",
                Username = "bob.s",
                Email = "bob.svoboda@example.com"
            },
            new UserEntity
            {
                Id = UserClaraId,
                FirstName = "Clara",
                LastName = "Dvorak",
                Username = "clara.d",
                Email = "clara.dvorak@example.com"
            },
            new UserEntity
            {
                Id = UserDavidId,
                FirstName = "David",
                LastName = "Marek",
                Username = "david.m",
                Email = "david.marek@example.com"
            });

        modelBuilder.Entity<LibraryEntity>().HasData(
            new
            {
                Id = LibraryAliceMainId,
                Name = "Alice Main Library",
                UserId = UserAliceId
            },
            new
            {
                Id = LibraryAliceIndieId,
                Name = "Alice Favorites",
                UserId = UserAliceId
            },
            new
            {
                Id = LibraryBobMainId,
                Name = "Bob Collection",
                UserId = UserBobId
            },
            new
            {
                Id = LibraryClaraMainId,
                Name = "Clara Story Games",
                UserId = UserClaraId
            },
            new
            {
                Id = LibraryDavidMainId,
                Name = "David Sandbox Library",
                UserId = UserDavidId
            },
            new
            {
                Id = LibraryDavidCoopId,
                Name = "David Co-op Nights",
                UserId = UserDavidId
            });

        modelBuilder.Entity<GameTitleEntity>().HasData(
            new
            {
                Id = GameHalfLifeId,
                Name = "Half-Life 2",
                Description = "Sci-fi first-person shooter focused on physics and storytelling.",
                PegiRating = 16,
                Category = "FPS",
                StudioId = StudioValveId
            },
            new
            {
                Id = GamePortal2Id,
                Name = "Portal 2",
                Description = "Puzzle-platform game based on portals and co-op challenges.",
                PegiRating = 12,
                Category = "Puzzle",
                StudioId = StudioValveId
            },
            new
            {
                Id = GameWitcher3Id,
                Name = "The Witcher 3",
                Description = "Open-world fantasy RPG following Geralt of Rivia.",
                PegiRating = 18,
                Category = "RPG",
                StudioId = StudioCdProjektId
            },
            new
            {
                Id = GameMinecraftId,
                Name = "Minecraft",
                Description = "Creative sandbox game focused on building, survival and exploration.",
                PegiRating = 7,
                Category = "Sandbox",
                StudioId = StudioMojangId
            },
            new
            {
                Id = GameBastionId,
                Name = "Bastion",
                Description = "Action RPG with narrated storytelling and hand-painted visuals.",
                PegiRating = 12,
                Category = "Action RPG",
                StudioId = StudioSupergiantId
            },
            new
            {
                Id = GameHadesId,
                Name = "Hades",
                Description = "Fast-paced roguelike dungeon crawler inspired by Greek mythology.",
                PegiRating = 12,
                Category = "Roguelike",
                StudioId = StudioSupergiantId
            });

        modelBuilder.Entity<LibraryGameTitleEntity>().HasData(
            new
            {
                Id = LinkAliceHalfLifeId,
                LibraryId = LibraryAliceMainId,
                GameTitleId = GameHalfLifeId
            },
            new
            {
                Id = LinkAlicePortalId,
                LibraryId = LibraryAliceMainId,
                GameTitleId = GamePortal2Id
            },
            new
            {
                Id = LinkBobWitcherId,
                LibraryId = LibraryBobMainId,
                GameTitleId = GameWitcher3Id
            },
            new
            {
                Id = LinkIndiePortalId,
                LibraryId = LibraryAliceIndieId,
                GameTitleId = GamePortal2Id
            },
            new
            {
                Id = LinkClaraHadesId,
                LibraryId = LibraryClaraMainId,
                GameTitleId = GameHadesId
            },
            new
            {
                Id = LinkClaraBastionId,
                LibraryId = LibraryClaraMainId,
                GameTitleId = GameBastionId
            },
            new
            {
                Id = LinkDavidMinecraftId,
                LibraryId = LibraryDavidMainId,
                GameTitleId = GameMinecraftId
            },
            new
            {
                Id = LinkDavidPortalId,
                LibraryId = LibraryDavidCoopId,
                GameTitleId = GamePortal2Id
            },
            new
            {
                Id = LinkDavidHadesId,
                LibraryId = LibraryDavidCoopId,
                GameTitleId = GameHadesId
            });
    }
}
