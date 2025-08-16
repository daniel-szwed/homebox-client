using System.Linq.Expressions;

namespace Arbresoft.Homebox.Client.Domain.Repositories;

public abstract record Specification<T>(
    Expression<Func<T, bool>>? Filter,
    SortOrder? SortOrder,
    Expression<Func<T, object>>? OrderBy,
    Func<IQueryable<T>, IQueryable<T>>[]? Includes,
    int? Take,
    int? Skip) where T : EntityBase;