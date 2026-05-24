using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using TaskFlow.Application.Common.Results;
using TaskFlow.Application.Features.Auth.Dtos.Auth.Response;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Entities.Identity;

namespace TaskFlow.Application.Features.Auth.Commands.RefreshToken
{
    public class RefreshTokenCommandHandler
    : IRequestHandler<RefreshTokenCommand, Result<AuthResponse>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;

        public RefreshTokenCommandHandler(
            UserManager<ApplicationUser> userManager,
            IJwtTokenGenerator jwtTokenGenerator)
        {
            _userManager = userManager;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        public async Task<Result<AuthResponse>> Handle(
            RefreshTokenCommand request,
            CancellationToken cancellationToken)
        {
            var user = await _userManager.Users
                .Include(u => u.RefreshTokens)
                .FirstOrDefaultAsync(u =>
                    u.RefreshTokens.Any(t => t.Token == request.RefreshToken),
                    cancellationToken);

            if (user == null)
                return Result<AuthResponse>.Failure("Invalid refresh token");

            var oldToken = user.RefreshTokens
                .FirstOrDefault(t => t.Token == request.RefreshToken);

            if (oldToken == null || oldToken.IsRevoked)
                return Result<AuthResponse>.Failure("Invalid refresh token");

            if (oldToken.Expires < DateTime.UtcNow)
                return Result<AuthResponse>.Failure("Refresh token expired");

            oldToken.IsRevoked = true;

            var newAccessToken = _jwtTokenGenerator.GenerateToken(user);

            var refreshToken = new Domain.Entities.Identity.RefreshToken
            {
                Token = GenerateRefreshToken(),
                Expires = DateTime.UtcNow.AddDays(7),
                Created = DateTime.UtcNow,
                UserId = user.Id
            };


            user.RefreshTokens.Add(refreshToken);

            await _userManager.UpdateAsync(user);

            return Result<AuthResponse>.Success(new AuthResponse
            {
                Token = await newAccessToken,
                RefreshToken = refreshToken.Token,
                Email = user.Email!,
                FullName = user.FullName
            });
        }

        public string GenerateRefreshToken()
        {
            var randomNumber = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }

    }
}
