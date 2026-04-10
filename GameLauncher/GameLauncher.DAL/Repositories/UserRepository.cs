using GameLauncher.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace GameLauncher.DAL.Repositories;

public class UserRepository : Repository<UserEntity>
{
    public UserRepository(GameLauncherDbContext context)
        : base(context)
    {
    }

    public override IQueryable<UserEntity> Get()
    {
        return DbSet
            .AsNoTracking()
            .Include(user => user.Libraries);
    }
}
