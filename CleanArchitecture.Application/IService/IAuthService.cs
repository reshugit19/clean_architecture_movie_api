using CleanArchitecture.Application.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Application.IService
{
    public interface IAuthService
    {
        // Task<string> LoginAsync(LoginDto dto);
         Task<AuthResponse> LoginAsync(LoginDto dto);
        string GenerateJwtToken(int userId, string username);
    }
}
