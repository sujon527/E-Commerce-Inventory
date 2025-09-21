using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using ECommerce.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Repositories
{
    public class GenericRepository<T> : IRepository<T> where T : class
    {
        protected readonly DbContext _ctx;
        protected readonly DbSet<T> _set;


        public GenericRepository(DbContext ctx)
        {
            _ctx = ctx;
            _set = ctx.Set<T>();
        }


        public async Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _set.FindAsync(new object?[] { id }, ct);


        public async Task AddAsync(T entity, CancellationToken ct = default)
        => await _set.AddAsync(entity, ct);


        public void Update(T entity) => _set.Update(entity);


        public void Remove(T entity) => _set.Remove(entity);


        public IQueryable<T> Query(Expression<Func<T, bool>>? predicate = null)
        => predicate is null ? _set.AsQueryable() : _set.Where(predicate);
    }
}
