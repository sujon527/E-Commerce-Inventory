
using System.Security.Cryptography;

using ECommerce.Application.DTOs;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Repositories;
using Microsoft.AspNetCore.Identity;




namespace ECommerce.Infrastructure.Security
{

    public class AuthService : IAuthService

    {
        private readonly IUserRepository _users;
        private readonly IRefreshTokenRepository _refreshTokens;
        private readonly IUnitOfWork _uow;
        private readonly JwtTokenService _jwt;
        private readonly Microsoft.AspNetCore.Identity.PasswordHasher<User> _hasher = new();
        public AuthService(IUserRepository users, IRefreshTokenRepository refreshTokens, IUnitOfWork uow, JwtTokenService jwt)
        { _users = users; _refreshTokens = refreshTokens; _uow = uow; _jwt = jwt; }


        public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct)
        {
            var existing = await _users.GetByEmailAsync(request.Email, ct);
            if (existing is not null) throw new InvalidOperationException("Email already registered.");


            var user = new User { Email = request.Email.Trim().ToLowerInvariant(), UserName = request.UserName.Trim() };
            user.PasswordHash = _hasher.HashPassword(user, request.Password);


            await _users.AddAsync(user, ct);
            await _uow.SaveChangesAsync(ct);


            var (token, exp) = _jwt.CreateToken(user);


            var rt = new RefreshToken
            {
                Token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64)),
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                UserId = user.Id
            };
            await _refreshTokens.AddAsync(rt, ct);
            await _uow.SaveChangesAsync(ct);


            return new AuthResponse(token, exp, rt.Token);
        }


        public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct)
        {
            var user = await _users.GetByEmailAsync(request.Email, ct) ?? throw new UnauthorizedAccessException("Invalid credentials.");
            var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
            if (result == PasswordVerificationResult.Failed)
                throw new UnauthorizedAccessException("Invalid credentials.");


            var (token, exp) = _jwt.CreateToken(user);
            var rt = new RefreshToken
            {
                Token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64)),
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                UserId = user.Id
            };
            await _refreshTokens.AddAsync(rt, ct);
            await _uow.SaveChangesAsync(ct);
            return new AuthResponse(token, exp, rt.Token);
        }


        public async Task<AuthResponse> RefreshAsync(RefreshRequest request, CancellationToken ct)
        {
            var token = await _refreshTokens.GetByTokenAsync(request.RefreshToken, ct) ?? throw new UnauthorizedAccessException("Invalid refresh token.");
            if (!token.IsActive) throw new UnauthorizedAccessException("Refresh token expired or revoked.");


            token.RevokedAt = DateTime.UtcNow;
            var (jwt, exp) = _jwt.CreateToken(token.User);


            var newRt = new RefreshToken
            {
                Token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64)),
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                UserId = token.UserId
            };
            await _refreshTokens.AddAsync(newRt, ct);
            await _uow.SaveChangesAsync(ct);


            return new AuthResponse(jwt, exp, newRt.Token);
        }
    }
    }

