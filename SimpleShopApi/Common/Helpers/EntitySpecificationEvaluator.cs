using Microsoft.EntityFrameworkCore;

namespace SimpleShopApi.Common.Helpers
{
    public static class EntitySpecificationEvaluator
    {
        public static IQueryable<TEntity> ApplySpecifications<TEntity>(this IQueryable<TEntity> baseQuery,
            EntitySpecification<TEntity> spec) where TEntity : class
        {

            if(spec.Criteria != null)
                baseQuery = baseQuery.Where(spec.Criteria);

            if (spec.IsOrderDescending)
                baseQuery = baseQuery.OrderByDescending(spec.OrderBy);
            else
                baseQuery = baseQuery.OrderBy(spec.OrderBy);

            baseQuery = baseQuery.Skip((spec.CurrentPage - 1) * spec.PageSize); 
            baseQuery = baseQuery.Take(spec.PageSize);



            return baseQuery;
        }
    }
}
