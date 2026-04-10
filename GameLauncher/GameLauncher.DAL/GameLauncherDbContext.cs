using Microsoft.EntityFrameworkCore;
using GameLauncher.DAL.Entities;

namespace GameLauncher.DAL;

public class GameLauncherDbContext : DbContext
{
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
    }
}
