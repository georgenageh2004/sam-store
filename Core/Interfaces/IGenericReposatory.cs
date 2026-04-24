using System;
using Core.Entities;

namespace Core.Interfaces;

public interface IGenericReposatory<T> where T : Base_class
{
    Task<T?> GetbyIdAsync(int id);
    Task<IReadOnlyList<T>> ListAllAsync();

    Task<T?> GetEntityWithSpecAsync(ISpesifacation<T> spec);
    Task<IReadOnlyList<T>> ListAsync(ISpesifacation<T> spec);

    Task<TResult?> GetEntityWithSpecAsync<TResult>(ISpeification<T, TResult> spec);
    Task<IReadOnlyList<TResult>> ListAsync<TResult>(ISpeification<T, TResult> spec);



    void Add(T entity);
    void Update(T entity);
    void Delete(T entity);
    Task<bool> SaveChangesAsync();
    bool Exist(int id);
    Task<int> CountAsync(ISpesifacation<T> spec);   
}
