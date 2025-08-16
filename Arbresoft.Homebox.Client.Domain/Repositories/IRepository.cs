namespace Arbresoft.Homebox.Client.Domain.Repositories;

public interface IRepository<TEntity> where TEntity : EntityBase
{
    void Add(TEntity entity);
    IQueryable<TEntity> GetMany(Specification<TEntity> specification);
    void Remove(TEntity entity);
    void Update(TEntity entity);
}