using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.DataAccess.Repository.IRepository
{
    public interface IRepository<T> where T : class
    {
        IQueryable<T> AsQueryable();
        Task<bool> AnyAsync(Expression<Func<T, bool>> filter);
        Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>>? filter = null,
            Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null, string ? includeProperties = null, int? skip = null, int? take = null, bool asNoTracking = true);

        // For projections
        Task<IEnumerable<TResult>> GetAllAsync<TResult>(
            Expression<Func<T, TResult>> selector, bool distinct = true,
            Expression<Func<T, bool>>? filter = null, bool asNoTracking = true,
            string? includeProperties = null, Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null, int? skip = null, int? take = null);
        Task<T> GetAsync(Expression<Func<T, bool>> filter,bool asNoTracking = true, string? includeProperties = null, bool ignoreQueryFilters = false);

        Task<TResult> GetAsync<TResult>(Expression<Func<T, TResult>> selector, Expression<Func<T, bool>> filter, bool asNoTracking = true, string? includeProperties = null, bool ignoreQueryFilters = false);

        Task<int> CountAsync(Expression<Func<T, bool>>? filter = null, string? includeProperties = null);

        Task AddAsync(T entity);
        Task AddRangeAsync(IEnumerable<T> entities);
        void Remove(T entity);
    }
}
