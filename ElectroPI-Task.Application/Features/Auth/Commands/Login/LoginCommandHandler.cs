using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using TaskFlow.Application.Common.Interfaces;
using TaskFlow.Application.Common.Results;
using TaskFlow.Application.Features.Auth.Commands.Login;
using TaskFlow.Application.Features.Auth.Dtos;
using TaskFlow.Application.Features.Auth.Dtos.Auth.Response;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Entities.Identity;

namespace TaskFlow.Application.Features.Auth.Commands.Login
{

    public class LoginCommandHandler : IRequestHandler<LoginRequest, Result<AuthResponse>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;
        private readonly IApplicationDbContext _applicationDbContext;

        public LoginCommandHandler(UserManager<ApplicationUser> userManager, IJwtTokenGenerator jwtTokenGenerator, IApplicationDbContext applicationDbContext)
        {
            _userManager = userManager;
            _jwtTokenGenerator = jwtTokenGenerator;
            _applicationDbContext = applicationDbContext;
        }

        public async Task<Result<AuthResponse>> Handle(
            LoginRequest request,
            CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);

            if (user == null)
                return Result<AuthResponse>.Failure("Invalid email or password");

            var isPasswordValid = await _userManager.CheckPasswordAsync(user, request.Password);

            if (!isPasswordValid)
                return Result<AuthResponse>.Failure("Invalid email or password");

            var token = _jwtTokenGenerator.GenerateToken(user);

            var refreshToken = new Domain.Entities.Identity.RefreshToken
            {
                Token = GenerateRefreshToken(),
                Expires = DateTime.UtcNow.AddDays(7),
                Created = DateTime.UtcNow,
                UserId = user.Id
            };

            _applicationDbContext.RefreshToken.Add(refreshToken);
            await _applicationDbContext.SaveChangesAsync();

            var response = new AuthResponse
            {
                Token = await token,
                Email = user.Email!,
                FullName = user.FullName,
                RefreshToken = refreshToken.Token
            };

            return Result<AuthResponse>.Success(response);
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