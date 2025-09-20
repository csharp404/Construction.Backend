using System.Linq.Expressions;

namespace Dashboard.Application.Interfaces;

public interface IGenericRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id);
    Task<IEnumerable<T>> GetAllAsync();
    Task AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteByObjectAsync(T entity);
    Task DeleteById(int id);
    Task<IQueryable<T>> Where(Expression<Func<T, bool>> predicate);
    Task<IQueryable<T>> Include(string include);
    Task<IOrderedQueryable<T>> OrderBy(Expression<Func<T, object>> orderBy);
    Task AddRangeAsync(IEnumerable<T> entities);
    Task UpdateRangeAsync(IEnumerable<T> entities);
    Task<IQueryable<T>> Pagination(int index = 0, int size = 10);
    Task<IQueryable<T>> Filter(
        Expression<Func<T, bool>>? predicate = null,
        string? include = null,
        Expression<Func<T, object>>? orderBy = null,
        int? index = null,
        int? size = null);



}