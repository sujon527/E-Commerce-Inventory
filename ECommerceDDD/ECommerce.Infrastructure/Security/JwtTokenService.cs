using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using ECommerce.Domain.Entities;
using Microsoft.IdentityModel.Tokens;

namespace ECommerce.Infrastructure.Security
{
    public class JwtTokenService
    {
        private readonly JwtOptions _opts;
        public JwtTokenService(JwtOptions opts) => _opts = opts;


        public (string token, DateTime expiresAt) CreateToken(User user)
        {
            var claims = new List<Claim>
       {
new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
new(JwtRegisteredClaimNames.Email, user.Email),
new("name", user.UserName)
};


            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_opts.Key));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expires = DateTime.UtcNow.AddMinutes(_opts.ExpiresMinutes);


            var token = new JwtSecurityToken(
            issuer: _opts.Issuer,
            audience: _opts.Audience,
            claims: claims,
            expires: expires,
            signingCredentials: creds);


            return (new JwtSecurityTokenHandler().WriteToken(token), expires);
        }
    }
}
