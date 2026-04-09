namespace GameLauncher.DAL.Repositories;

public interface IRepository<TEntity> where TEntity : class
{
    // Vrátí všechna data. IQueryable umožnuje EF Core 
    // efektivně filtrovat data až v databázi.
    IQueryable<TEntity> Get();
    
    // Zakladni operace s daty 
    void Insert(TEntity entity);
    void Update(TEntity entity);
    void Delete(Guid id);
}