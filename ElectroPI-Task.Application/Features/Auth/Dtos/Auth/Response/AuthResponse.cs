using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskFlow.Application.Features.Auth.Dtos.Auth.Response
{
    public class AuthResponse
    {
        public string Token { get; set; } = default!;

        public string RefreshToken { get; set; } = default!;

        public string Email { get; set; } = default!;

        public string FullName { get; set; } = default!;
    }
}
