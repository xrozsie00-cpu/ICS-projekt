using GameLauncher.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace GameLauncher.DAL.Repositories;

public class GameTitleRepository : Repository<GameTitleEntity>
{
    public GameTitleRepository(GameLauncherDbContext context)
        : base(context)
    {
    }

    public override IQueryable<GameTitleEntity> Get()
    {
        return DbSet
            .AsNoTracking()
            .Include(gameTitle => gameTitle.Studio)
            .Include(gameTitle => gameTitle.LibraryGameTitles)
            .ThenInclude(link => link.Library);
    }
}
