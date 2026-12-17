using app.DTOs.Login;
using app.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

[ApiController]
[Route("api/login")]
public class LoginController : ControllerBase
{
    private readonly global::app.Services.Login _service;

    public LoginController(global::app.Services.Login service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Login(Request request, CancellationToken cancellationToken)
    {
        try
        {
            Response result = await _service.LoginAsync(request, cancellationToken);
            return Ok(result);
        }
        catch (UnauthorizedException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }
}
