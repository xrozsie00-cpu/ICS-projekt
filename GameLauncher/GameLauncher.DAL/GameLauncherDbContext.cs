using Microsoft.EntityFrameworkCore;
using GameLauncher.DAL.Entities;

namespace GameLauncher.DAL;

public class GameLauncherDbContext : DbContext
{
    // Konstruktor je nutný pro předávání nastavení (např. cesty k DB)
    public GameLauncherDbContext(DbContextOptions<GameLauncherDbContext> options) 
        : base(options)
    {
    }

    // Tady definuješ tabulky (DbSety)
    public DbSet<GameTitleEntity> GameTitles { get; set; } = null!;
    public DbSet<UserEntity> Users { get; set; } = null!;
    public DbSet<LibraryEntity> Libraries { get; set; } = null!;
    public DbSet<StudioEntity> Studios { get; set; } = null!;

    // Tato metoda se volá při vytváření modelu - zde EF nastavuje vazby
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
       //doplnit pripadny chovani v dalsich fazich
    }
}