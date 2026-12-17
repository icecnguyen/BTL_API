using app.DTOs.Register;
using app.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

[ApiController]
[Route("api/register")]
public class RegisterController : ControllerBase
{
    private readonly global::app.Services.Register _service;

    public RegisterController(global::app.Services.Register service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Register(Request request, CancellationToken cancellationToken)
    {
        try
        {
            Response result = await _service.RegisterAsync(request, cancellationToken);

            return StatusCode(StatusCodes.Status201Created, result);
        }
        catch (ConflictException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
}