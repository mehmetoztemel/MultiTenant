using MultiTenant.DTOs;
using MultiTenant.DTOs.Auth;

namespace MultiTenant.Services.Interfaces
{
    public interface IAuthService
    {
        Task<ApiResponse<object>> RegisterAsync(RegisterDto dto);

        Task<ApiResponse<LoginResponse>> Login(LoginDto dto);
    }
}