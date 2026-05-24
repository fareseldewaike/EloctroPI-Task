using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskFlow.Application.Common.Results;
using TaskFlow.Application.Features.Auth.Dtos.Auth.Response;

namespace TaskFlow.Application.Features.Auth.Commands.Register
{
    public class RegisterRequest : IRequest<Result<AuthResponse>>
    {
        public string FullName { get; set; } = default!;

        public string Email { get; set; } = default!;

        public string Password { get; set; } = default!;
        public string ConfirmPassword { get; set; } = default!;
    }
}
