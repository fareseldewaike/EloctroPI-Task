using MediatR;
using Microsoft.AspNetCore.Identity;
using TaskFlow.Application.Common.Results;
using TaskFlow.Application.Features.Auth.Commands.Register;
using TaskFlow.Application.Features.Auth.Dtos.Auth.Response;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Entities.Identity;

namespace TaskFlow.Application.Features.Auth.Commands.Register
{
    public class RegisterCommandHandler : IRequestHandler<RegisterRequest, Result<AuthResponse>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;

        public RegisterCommandHandler(UserManager<ApplicationUser> userManager, IJwtTokenGenerator jwtTokenGenerator)
        {
            _userManager = userManager;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        public async Task<Result<AuthResponse>> Handle(
            RegisterRequest request,
            CancellationToken cancellationToken)
        {
            var user = new ApplicationUser
            {
                UserName = request.Email,
                Email = request.Email,
                FullName = request.FullName
            };

            var result = await _userManager.CreateAsync(user, request.Password);

            if (!result.Succeeded)
            {
                var errors = result.Errors
                    .Select(e => e.Description)
                    .ToList();

                return Result<AuthResponse>.Failure(errors);
            }

            _userManager.AddToRoleAsync(user, "User").Wait();

            var token = _jwtTokenGenerator.GenerateToken(user);

            var response = new AuthResponse
            {
                Token = await token,
                Email = user.Email,
                FullName = user.FullName
            };

            return Result<AuthResponse>.Success(response);
        }
    }
}