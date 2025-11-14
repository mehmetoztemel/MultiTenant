using Microsoft.AspNetCore.Mvc;
using MultiTenant.DTOs.Auth;
using MultiTenant.Services.Interfaces;

namespace MultiTenant.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthService _authService) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        var result = await _authService.RegisterAsync(dto);
        if (!result.Success)
            return BadRequest(result);
        return Ok(result);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var result = await _authService.Login(dto);
        if (!result.Success)
        {
            if (result.StatusCode == 401)
                return Unauthorized(result);
            return BadRequest(result);
        }
        return Ok(result);
    }
}