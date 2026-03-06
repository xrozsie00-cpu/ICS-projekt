using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace GameLauncher.DAL;

public class GameLauncherDbContextFactory : IDesignTimeDbContextFactory<GameLauncherDbContext>
{
    public GameLauncherDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<GameLauncherDbContext>();
        
        // Pouzij SQLite a db pojmenuj GameLauncher.db"
        optionsBuilder.UseSqlite("Data Source=GameLauncher.db");

        return new GameLauncherDbContext(optionsBuilder.Options);
    }
}