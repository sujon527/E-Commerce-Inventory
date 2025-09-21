using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Repositories;
using ECommerce.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Repositories
{
    public class RefreshTokenRepository : GenericRepository<RefreshToken>, IRefreshTokenRepository
    {
        public RefreshTokenRepository(AppDbContext ctx) : base(ctx) { }


        public Task<RefreshToken?> GetByTokenAsync(string token, CancellationToken ct)
        => _set.Include(r => r.User).SingleOrDefaultAsync(r => r.Token == token, ct);
    }
}
