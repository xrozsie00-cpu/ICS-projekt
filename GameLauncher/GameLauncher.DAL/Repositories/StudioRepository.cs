using GameLauncher.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace GameLauncher.DAL.Repositories;

public class StudioRepository : Repository<StudioEntity>
{
    public StudioRepository(GameLauncherDbContext context)
        : base(context)
    {
    }

    public override IQueryable<StudioEntity> Get()
    {
        return DbSet
            .AsNoTracking()
            .Include(studio => studio.Games);
    }
}
