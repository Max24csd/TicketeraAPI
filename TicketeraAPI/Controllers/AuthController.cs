using Microsoft.AspNetCore.Mvc;
using TicketeraAPI.Application.Interfaces;

namespace TicketeraAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public IActionResult Login(string username, string password)
    {
        var token = _authService.Login(username, password);

        if (string.IsNullOrEmpty(token))
            return Unauthorized("Usuario o contraseña incorrectos");

        return Ok(new { token });
    }
}