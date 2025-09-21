using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.DTOs
{
    public record RegisterRequest(
     [property: Required, EmailAddress] string Email,
 [property: Required, MinLength(6)] string Password,
 [property: Required] string UserName
 );


    public record LoginRequest(
    [property: Required, EmailAddress] string Email,
    [property: Required] string Password
    );


    public record AuthResponse(string AccessToken, DateTime ExpiresAt, string? RefreshToken = null);


    public record RefreshRequest([property: Required] string RefreshToken);
}
