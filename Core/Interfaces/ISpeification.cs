using System;
using System.Linq.Expressions;

namespace Core.Interfaces;

public interface ISpesifacation<T>
{
    Expression<Func<T, bool>>? Criteria { get; }
    Expression<Func<T, object>>? OrderBy { get; }
    Expression<Func<T, object>>? OrderByDesc { get; }
    bool IsDistinct { get; }
     int? Take { get; }
    int? Skip { get; }
    bool IsPaginationEnabled { get; }
    IQueryable<T> ApplyCriteria(IQueryable<T> query);
}
public interface ISpeification<T,Tresult>: ISpesifacation<T>
{
    Expression<Func<T, Tresult>>? Select { get; }
}
