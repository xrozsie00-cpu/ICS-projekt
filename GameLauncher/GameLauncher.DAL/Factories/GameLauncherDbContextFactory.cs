using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace GameLauncher.DAL;

public class GameLauncherDbContextFactory : IDesignTimeDbContextFactory<GameLauncherDbContext>, IDbContextFactory<GameLauncherDbContext>
{
    //for migrations
    public GameLauncherDbContext CreateDbContext(string[] args) => CreateDbContext();

    //for MAUI app
    public GameLauncherDbContext CreateDbContext()
    {
        var optionsBuilder = new DbContextOptionsBuilder<GameLauncherDbContext>();
        
        optionsBuilder.UseSqlite("Data Source=GameLauncher.db");

        return new GameLauncherDbContext(optionsBuilder.Options);
    }
}