using System;
using System.Linq.Expressions;
using Core.Interfaces;

namespace Core.Specifications;

public class BaseSpecification<T>(Expression<Func<T, bool>>? criteria) : ISpesifacation<T>
{
    protected BaseSpecification() : this(null) { }

    public Expression<Func<T, bool>>? Criteria => criteria;

    public Expression<Func<T, object>>? OrderBy { get; private set; }

    public Expression<Func<T, object>>? OrderByDesc { get; private set; }


/// <summary>
/// ////
/// </summary>
    public bool IsDistinct {get; private set;}

    public int? Take {get; private set;}

    public int? Skip{get; private set;}

    public bool IsPaginationEnabled {get; private set;}

    public IQueryable<T> ApplyCriteria(IQueryable<T>query)
    {
       if (Criteria != null)
        {
            query = query.Where(Criteria);
        }
        return query;
    }

    protected void AddOrderedBy(Expression<Func<T, object>> orderByExpression)
    {
        OrderBy = orderByExpression;
    }
    protected void AddOrderedByDesc(Expression<Func<T, object>> orderByDescExpression)
    {
        OrderByDesc = orderByDescExpression;
    }
    
    protected void ApplyDistinct()
    {
        IsDistinct = true;
    }

protected void ApplyPagination(int skip , int take)
    {
        Skip = skip;
        Take = take;
        IsPaginationEnabled = true;
    }


};
public class BaseSpecification<T , TResult>(Expression<Func<T, bool>>? criteria) : 
BaseSpecification<T>(criteria), ISpeification<T,TResult>
{
     protected BaseSpecification() : this(null) { }
  public  Expression<Func<T, TResult>>? Select { get;  private set; }

protected void AddSelect(Expression<Func<T, TResult>> selectExpression)
    {
        Select = selectExpression;
    }
    Expression<Func<T, TResult>>? ISpeification<T, TResult>.Select => Select;
}
