using System;
using Core.Entities;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data.DataSeed;

public class GenericReposatory<T>(storeContext context) : IGenericReposatory<T> where T : Base_class
{
    public void Add(T entity)
    {
    context.Set<T>().Add(entity);
    }

    public  async Task<int> CountAsync(ISpesifacation<T> spec)
    {
       var query=context.Set<T>().AsQueryable();
         query=spec.ApplyCriteria(query);
         return await query.CountAsync();
    }

    public void Delete(T entity)
    {
        context.Set<T>().Remove(entity);
    }

    public bool Exist(int id)
    {
        return context.Set<T>().Any(x => x.Id == id);
    }

    public async Task<T?> GetbyIdAsync(int id)
    {
        return await context.Set<T>().FindAsync(id);
    }

    public async Task<T?> GetEntityWithSpecAsync(ISpesifacation<T> spec)
    {
        return await ApplySpecification(spec).FirstOrDefaultAsync();
    }



    public  async Task<TResult?> GetEntityWithSpecAsync<TResult>(ISpeification<T, TResult> spec)
    {
        return await ApplySpecification(spec).FirstOrDefaultAsync();
    }



    public async Task<IReadOnlyList<T>> ListAllAsync()
    {
        return await context.Set<T>().ToListAsync();
    }

    public async Task<IReadOnlyList<T>> ListAsync(ISpesifacation<T> spec)
    {
       return await ApplySpecification(spec).ToListAsync();
    }




    public async Task<IReadOnlyList<TResult>> ListAsync<TResult>(ISpeification<T, TResult> spec)
    {
        return await ApplySpecification(spec).ToListAsync();
    }




    public async Task<bool> SaveChangesAsync()
    {
        return await context.SaveChangesAsync() > 0;
    }

    public void Update(T entity)
    {
        context.Set<T>().Attach(entity);
        context.Entry(entity).State = EntityState.Modified;
    }
    private IQueryable<T> ApplySpecification(ISpesifacation<T> spec)
    {
        return SpecificationEvaluator<T>.GetQuery(context.Set<T>().AsQueryable(), spec);
    }
    private IQueryable<TResult> ApplySpecification<TResult>(ISpeification<T, TResult> spec)
    {
        return SpecificationEvaluator<T>.GetQuery<T, TResult>(context.Set<T>().AsQueryable(), spec);
    }
}
