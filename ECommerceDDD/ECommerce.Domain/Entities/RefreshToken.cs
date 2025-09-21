using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Domain.Entities
{
    public class RefreshToken : BaseEntity
    {
        public string Token { get; set; } = default!;
        public DateTime ExpiresAt { get; set; }
        public DateTime? RevokedAt { get; set; }


        public Guid UserId { get; set; }
        public User User { get; set; } = default!;


        public bool IsActive => RevokedAt == null && DateTime.UtcNow < ExpiresAt;
    }
}
