using ClinicManagement.DataAccess.Data;
using ClinicManagement.DataAccess.Repository.IRepository;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.DataAccess.Repository
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly ApplicationDbContext _db;
        internal DbSet<T> dbSet;

        public Repository(ApplicationDbContext db)
        {
            _db = db;
            this.dbSet = _db.Set<T>();
        }
        public IQueryable<T> AsQueryable()
        {
            return dbSet.AsQueryable();
        }
        public async Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>>? filter = null,
            Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null, string ? includeProperties = null, int? skip = null, int? take = null, bool asNoTracking = true)
        {
            var query = BuildQuery(filter, includeProperties, orderBy);

            if(asNoTracking)
            {
                query = query.AsNoTracking();
            }

            if (skip.HasValue)
            {
                query = query.Skip(skip.Value);
            }

            if (take.HasValue)
                query = query.Take(take.Value);

            return await query.ToListAsync();
        }

        // For projections
        public async Task<IEnumerable<TResult>> GetAllAsync<TResult>(
        Expression<Func<T, TResult>> selector, bool distinct = true,
        Expression<Func<T, bool>>? filter = null, bool asNoTracking = true,
        string? includeProperties = null, Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null, int? skip = null, int? take = null)
        {
            var query = BuildQuery(filter, includeProperties, orderBy, distinct);

            if(asNoTracking)
            {
                query = query.AsNoTracking();
            }

            if (skip.HasValue)
            {
                query = query.Skip(skip.Value);
            }

            if (take.HasValue)
            {
                query = query.Take(take.Value);
            }

            var projectedQuery = query.Select(selector);

            if (distinct)
            {
                projectedQuery = projectedQuery.Distinct();
            }


            return await projectedQuery.ToListAsync();
        }

        public async Task<T> GetAsync(Expression<Func<T, bool>> filter, bool asNoTracking = true, string? includeProperties = null, bool ignoreQueryFilters = false)
        {
            var query = BuildQuery(filter, includeProperties);
            if (ignoreQueryFilters)
            {
                //this disables global filters like IsDeleted
                query = query.IgnoreQueryFilters();
            }
            if (asNoTracking)
            {
                query = query.AsNoTracking();
            }

            return await query.FirstOrDefaultAsync();
        }

        public virtual async Task AddAsync(T entity)
        {
            await dbSet.AddAsync(entity);
        }
        public virtual async Task<bool> AnyAsync(Expression<Func<T, bool>> filter)
        {
            return await dbSet.AnyAsync(filter);
        }
        public void Remove(T entity)
        {
            dbSet.Remove(entity);
        }

        public async Task<int> CountAsync(Expression<Func<T, bool>>? filter = null, string? includeProperties = null)
        {
            var query = BuildQuery(filter, includeProperties);

            return await query.CountAsync();
        }

        private IQueryable<T> BuildQuery(
            Expression<Func<T, bool>>? filter = null,
            string? includeProperties = null, Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null, bool distinct = false)
        {
            IQueryable<T> query = dbSet;

            if (filter != null)
            {
                query = query.Where(filter);
            }

            if (includeProperties != null)
            {
                foreach (var includeProp in includeProperties.Split(',', StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProp);
                }
            }

            if(distinct)
            {
                query = query.Distinct();
            }

            if (orderBy != null)
            {
                query = orderBy(query);
            }

            return query;
        }

        public Task<TResult> GetAsync<TResult>(Expression<Func<T, TResult>> selector,Expression<Func<T, bool>> filter, bool asNoTracking = true, string? includeProperties = null, bool ignoreQueryFilters = false)
        {
            var query = BuildQuery(filter, includeProperties);
            if (ignoreQueryFilters)
            {
                query = query.IgnoreQueryFilters();
            }
            if (asNoTracking)
            {
                query = query.AsNoTracking();
            }
            return query.Select(selector).FirstOrDefaultAsync();
        }

        public async Task AddRangeAsync(IEnumerable<T> entities)
        {
            await dbSet.AddRangeAsync(entities);
        }
    }
}
