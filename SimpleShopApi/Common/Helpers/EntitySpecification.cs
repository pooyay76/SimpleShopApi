#nullable enable
using System.Linq.Expressions;
public  class EntitySpecification<TEntity>
{
    private static int maxPageSize = 50;
    public int PageSize { get; init; }
    public int CurrentPage { get; init; }

    public Expression<Func<TEntity, bool>>? Criteria { get; init; }

    public bool IsOrderDescending { get; set; }
    public Expression<Func<TEntity, object>> OrderBy { get; init; }

    public EntitySpecification(int currentPage, int pageSize,
        Expression<Func<TEntity, object>> orderBy, bool isOrderDescending,
        Expression<Func<TEntity, bool>>? criteria=null)
    {
        PageSize = pageSize > maxPageSize? maxPageSize:pageSize;
        CurrentPage = currentPage;
        Criteria = criteria;
        OrderBy = orderBy;
        IsOrderDescending = isOrderDescending;
    }
}
