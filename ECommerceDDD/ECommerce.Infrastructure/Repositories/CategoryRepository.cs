using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Repositories;
using ECommerce.Infrastructure.Persistence;
using Microsoft.Extensions.Logging;

namespace ECommerce.Infrastructure.Repositories
{
    public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
    {
        private readonly ILogger<CategoryRepository> _logger;
        public CategoryRepository(AppDbContext ctx, ILogger<CategoryRepository> logger) : base(ctx)
        {
            _logger = logger;
        }
    }
}
