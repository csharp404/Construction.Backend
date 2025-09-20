using Dashboard.Application.Interfaces;
using Dashboard.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Dashboard.Infrastructure.Repository;

public class GenericRepository<T> (ApplicationDbContext _context) : IGenericRepository<T> where T : class    
{
    public async Task<T?> GetByIdAsync(int id)
    {
       var entity  = await _context.Set<T>().FindAsync(id);
       return entity;

    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        var entities = _context.Set<T>().AsEnumerable();
        return entities;
    }

    public Task AddAsync(T entity)
    {
       _context.Set<T>().Add(entity);
       _context.SaveChanges();
       return Task.CompletedTask;
    }

    public Task UpdateAsync(T entity)
    {
        _context.Set<T>().Update(entity);
        _context.SaveChanges();
        return Task.CompletedTask;
    }

    public Task DeleteByObjectAsync(T entity)
    {
       _context.Set<T>().Remove(entity);
        _context.SaveChanges();
        return Task.CompletedTask;
    }

    public Task DeleteById(int id)
    {
        var entity = _context.Set<T>().Find(id);
        if (entity != null)
        {
            _context.Set<T>().Remove(entity);
            _context.SaveChanges();
        }
        return Task.CompletedTask;
    }

    public Task AddRangeAsync(IEnumerable<T> entities)
    {
        _context.Set<T>().AddRangeAsync(entities);
        _context.SaveChanges();
        return Task.CompletedTask;
    }
    
    public Task UpdateRangeAsync(IEnumerable<T> entities)
    {
        _context.Set<T>().UpdateRange(entities);
        _context.SaveChanges();
        return Task.CompletedTask;
    }


    public Task<IQueryable<T>> Where(Expression<Func<T, bool>> predicate)
    {
        var entities = _context.Set<T>().Where(predicate);
        return Task.FromResult(entities);
    }

    public Task<IQueryable<T>> Include(string include)
    {
        var entities = _context.Set<T>().Include(include);
        return Task.FromResult(entities);
    }

    public Task<IOrderedQueryable<T>> OrderBy(Expression<Func<T, object>> orderBy)
    {
        var entities = _context.Set<T>().OrderBy(orderBy);
        return Task.FromResult(entities);
    }

    public Task<IQueryable<T>> Pagination(int index = 0, int size = 10)
    {
        var entities =  _context.Set<T>().Skip(index * size).Take(size);
        return Task.FromResult(entities);
    }

    public async Task<IQueryable<T>> Filter(
        Expression<Func<T, bool>>? predicate = null,
        string? include = null,
        Expression<Func<T, object>>? orderBy = null,
        int? index = null,
        int? size = null)
    {
        IQueryable<T> query = _context.Set<T>().AsQueryable();

        
        if (predicate != null)
            query = query.Where(predicate);

       
        if (!string.IsNullOrWhiteSpace(include))
            query = query.Include(include);

       
        if (orderBy != null)
            query = query.OrderBy(orderBy);

        
        if (index.HasValue && size.HasValue)
            query = query.Skip(index.Value * size.Value).Take(size.Value);

        return await Task.FromResult(query);
    }
}