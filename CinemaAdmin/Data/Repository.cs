using CinemaAdmin.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaAdmin.Data;

public interface IRepository<T> where T : class, IEntity
{
    IQueryable<T> Query { get; }
    Task<T?> FindAsync(int id);
    void Add(T entity);
    void Remove(T entity);
    Task SaveAsync();
}

public sealed class EfRepository<T>(CinemaDbContext context) : IRepository<T> where T : class, IEntity
{
    public IQueryable<T> Query => context.Set<T>();
    public async Task<T?> FindAsync(int id) => await context.Set<T>().FindAsync(id);
    public void Add(T entity) => context.Set<T>().Add(entity);
    public void Remove(T entity) => context.Set<T>().Remove(entity);
    public async Task SaveAsync() => await context.SaveChangesAsync();
}
