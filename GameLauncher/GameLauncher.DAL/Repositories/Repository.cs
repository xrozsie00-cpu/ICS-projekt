using Microsoft.EntityFrameworkCore;

namespace GameLauncher.DAL.Repositories;

public class Repository<TEntity> : IRepository<TEntity> where TEntity : class
{
    protected readonly GameLauncherDbContext Context;
    protected readonly DbSet<TEntity> DbSet;

    public Repository(GameLauncherDbContext context)
    {
        Context = context;
        DbSet = context.Set<TEntity>();
    }

    public virtual IQueryable<TEntity> Get()
    {
        return DbSet.AsNoTracking();
    }

    public virtual void Insert(TEntity entity)
    {
        DbSet.Add(entity);
        Context.SaveChanges();
    }

    public virtual void Update(TEntity entity)
    {
        var existingEntity = FindTrackedEntity(entity)
            ?? throw new InvalidOperationException($"Entity {typeof(TEntity).Name} was not found.");

        Context.Entry(existingEntity).CurrentValues.SetValues(entity);
        Context.SaveChanges();
    }

    public virtual void Delete(Guid id)
    {
        var entity = DbSet.Find(id)
            ?? throw new InvalidOperationException($"Entity {typeof(TEntity).Name} with id {id} was not found.");

        DbSet.Remove(entity);
        Context.SaveChanges();
    }

    private TEntity? FindTrackedEntity(TEntity entity)
    {
        var entityType = Context.Model.FindEntityType(typeof(TEntity))
            ?? throw new InvalidOperationException($"Entity type {typeof(TEntity).Name} is not part of the DbContext model.");

        var primaryKey = entityType.FindPrimaryKey()
            ?? throw new InvalidOperationException($"Entity type {typeof(TEntity).Name} does not have a primary key.");

        var keyValues = primaryKey.Properties
            .Select(property =>
            {
                var propertyInfo = typeof(TEntity).GetProperty(property.Name)
                    ?? throw new InvalidOperationException($"Primary key property {property.Name} was not found on {typeof(TEntity).Name}.");

                return propertyInfo.GetValue(entity);
            })
            .ToArray();

        return DbSet.Find(keyValues);
    }
}
