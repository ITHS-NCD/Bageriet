using Core.Entities;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class QueryGenerator<T> where T : BaseEntity
{
    public static IQueryable<T> CreateQuery(IQueryable<T> predicate, ISpecification<T> specification)
    {
        if (specification.Predicate is not null)
        {
            predicate = predicate.Where(specification.Predicate);
        }
        if (specification.OrderByAscending is not null)
        {
            predicate = predicate.OrderBy(specification.OrderByAscending);
        }

        predicate = specification.Includes.Aggregate(predicate, (current, include) => current.Include(include));
        predicate = specification.ThenIncludes.Aggregate(predicate, (current, include) => current.Include(include));

        return predicate;
    }
}
