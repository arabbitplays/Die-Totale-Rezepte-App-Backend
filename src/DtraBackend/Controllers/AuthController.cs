using DtraBackend.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DtraBackend.Controllers;

[ApiController]
public sealed class AuthController : ControllerBase
{
    [HttpPost("login")]
    [Authorize]
    public ActionResult<LoginResponse> Login()
    {
        return Ok(new LoginResponse(true, User.Identity?.Name));
    }

    [HttpPost("logout")]
    public IActionResult Logout()
    {
        return Ok();
    }
}
