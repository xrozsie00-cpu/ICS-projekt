using GameLauncher.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace GameLauncher.DAL.Repositories;

public class LibraryRepository : Repository<LibraryEntity>
{
    public LibraryRepository(GameLauncherDbContext context)
        : base(context)
    {
    }

    public override IQueryable<LibraryEntity> Get()
    {
        return DbSet
            .AsNoTracking()
            .Include(library => library.Owner)
            .Include(library => library.LibraryGameTitles)
            .ThenInclude(link => link.GameTitle)
            .ThenInclude(game => game.Studio);
    }
}
