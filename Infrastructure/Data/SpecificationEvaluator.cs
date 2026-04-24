using System;
using System.Linq;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using Core.Entities;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore.Update;

namespace Infrastructure.Data;

public class SpecificationEvaluator<T> where T : Base_class
{
    public static IQueryable<T> GetQuery(IQueryable<T> inputQuery, ISpesifacation<T> spec)
    {
        var query = inputQuery;

        if (spec.Criteria != null)
        {
            query = query.Where(spec.Criteria);
        }
        if (spec.OrderBy != null)
        {
            query = query.OrderBy(spec.OrderBy);
        }
        if (spec.OrderByDesc != null)
        {
            query = query.OrderByDescending(spec.OrderByDesc);
        }
        if (spec.IsDistinct)
        {
            query = query.Distinct();
        }
        if(spec.IsPaginationEnabled)
        {
            query=query.Skip(spec.Skip ?? 0)
                         .Take(spec.Take ?? int.MaxValue);
        }


        return query;
    }

    public static IQueryable<TResult> GetQuery<TSpec, TResult>(IQueryable<T> inputQuery,
     ISpeification<T, TResult> spec)
    {
        var query = inputQuery;

        if (spec.Criteria != null)
        {
            query = query.Where(spec.Criteria);
        }
        if (spec.OrderBy != null)
        {
            query = query.OrderBy(spec.OrderBy);
        }
        if (spec.OrderByDesc != null)
        {
            query = query.OrderByDescending(spec.OrderByDesc);
        }

        var selectquery = query as IQueryable<TResult>;
        if (spec.Select != null)
        {
            selectquery = query.Select(spec.Select);
        }
        if (spec.IsDistinct)
        {
            selectquery = selectquery.Distinct();
        }
         if(spec.IsPaginationEnabled)
        {
            selectquery=selectquery.Skip(spec.Skip ?? 0)
                         .Take(spec.Take ?? int.MaxValue);
        }
        return selectquery?? query.Cast<TResult>();
        // throw new InvalidOperationException("Select expression is not defined in the specification.");
        // return query.Select(spec.Select);
    }
    

}
