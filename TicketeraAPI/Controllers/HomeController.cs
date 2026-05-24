using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TicketeraAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HomeController : ControllerBase
{
    [Authorize]
    [HttpGet("privado")]
    public IActionResult Privado()
    {
        return Ok("Acceso con JWT");
    }

    [Authorize(Roles = "admin")]
    [HttpGet("admin")]
    public IActionResult Admin()
    {
        return Ok("Solo ADMIN");
    }

    [Authorize(Roles = "user")]
    [HttpGet("user")]
    public IActionResult SoloUser()
    {
        return Ok("Solo USER");
    }
}