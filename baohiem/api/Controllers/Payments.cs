using System.Security.Claims;
using app.DTOs.Payments;
using app.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

[ApiController]
[Route("api/payments")]
[Authorize]
public class PaymentsController : ControllerBase
{
    private readonly global::app.Services.Payments _service;

    public PaymentsController(global::app.Services.Payments service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int? maHoaDon,
        [FromQuery] string? pttt,
        [FromQuery] string? trangThai,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var (userId, role) = GetCurrentUser();
            PagedResponse result = await _service.GetAllAsync(userId, role, maHoaDon, pttt, trangThai, page, pageSize, cancellationToken);
            return Ok(result);
        }
        catch (BadRequestException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        try
        {
            var (userId, role) = GetCurrentUser();
            Response result = await _service.GetByIdAsync(id, userId, role, cancellationToken);
            return Ok(result);
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ForbiddenException ex)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { message = ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var (userId, role) = GetCurrentUser();
            Response result = await _service.CreateAsync(request, userId, role, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (BadRequestException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (ForbiddenException ex)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { message = ex.Message });
        }
        catch (ConflictException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    private (int UserId, string Role) GetCurrentUser()
    {
        string? idValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(idValue, out int userId))
        {
            throw new UnauthorizedAccessException("không xác định được người dùng từ token.");
        }

        string role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
        return (userId, role);
    }
}
