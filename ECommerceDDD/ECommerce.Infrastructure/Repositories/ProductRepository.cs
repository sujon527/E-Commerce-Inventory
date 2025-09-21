using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Repositories;
using ECommerce.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ECommerce.Infrastructure.Repositories
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        private readonly ILogger<ProductRepository> _logger;


        // DI: DbContext + ILogger injected into repository
        public ProductRepository(AppDbContext ctx, ILogger<ProductRepository> logger) : base(ctx)
        {
            _logger = logger;
        }


        public IQueryable<Product> QueryWithCategory()
        => _set.Include(p => p.Category).AsQueryable();
    }
}
