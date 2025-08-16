using Arbresoft.Homebox.Client.Domain;
using Arbresoft.Homebox.Client.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Arbresoft.Homebox.Client.Infrastructure.Repositories;

public class Repository<TEntity>(AppDbContext context) : IRepository<TEntity> where TEntity : EntityBase
{
    public void Add(TEntity entity)
    {
        context.Set<TEntity>().Attach(entity);
        context.Entry(entity).State = EntityState.Added;
    }

    public IQueryable<TEntity> GetMany(Specification<TEntity> specification)
    {
        var queryable = context.Set<TEntity>().AsQueryable();

        if (specification.Filter is not null)
        {
            queryable = queryable.Where(specification.Filter);
        }
            
        if (specification.SortOrder is not null && specification.OrderBy is not null)
        {
            queryable = specification.SortOrder == SortOrder.Ascending
                ? queryable.OrderBy(specification.OrderBy)
                : queryable.OrderByDescending(specification.OrderBy);
        }

        if (specification.Includes is not null)
        {
            foreach (var include in specification.Includes)
            {
                queryable = include(queryable);
            }
        }

        if (specification.Skip is not null && specification.Take is not null)
        {
            queryable = queryable
                .Skip(specification.Skip.Value)
                .Take(specification.Take.Value);
        }
            
        return queryable;
    }

    public void Remove(TEntity entity)
    {
        context.Set<TEntity>().Attach(entity);
        context.Entry(entity).State = EntityState.Deleted;
    }

    public void Update(TEntity entity)
    {
        context.Set<TEntity>().Attach(entity);
        context.Entry(entity).State = EntityState.Modified;
    }
}
