namespace GameLauncher.DAL.Repositories;

public interface IRepository<TEntity> where TEntity : class
{
    // Returns all data. IQueryable lets EF Core apply filters directly in the database.
    IQueryable<TEntity> Get();

    // Basic data operations 
    void Insert(TEntity entity);
    void Update(TEntity entity);
    void Delete(Guid id);
}