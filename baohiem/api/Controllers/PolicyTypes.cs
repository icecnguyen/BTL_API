using app.DTOs.PolicyTypes;
using app.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

[ApiController]
[Route("api/policy-types")]
public class PolicyTypesController : ControllerBase
{
    private readonly global::app.Services.PolicyTypes _service;

    public PolicyTypesController(global::app.Services.PolicyTypes service)
    {
        _service = service;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? search,
        [FromQuery] bool? onlyActive = true,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        bool? effectiveOnlyActive = User.IsInRole("admin") ? onlyActive : true;
        PagedResponse result = await _service.GetAllAsync(search, effectiveOnlyActive, page, pageSize, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        try
        {
            bool includeInactive = User.IsInRole("admin");
            Response result = await _service.GetByIdAsync(id, includeInactive, cancellationToken);
            return Ok(result);
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPost]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Create(CreateRequest request, CancellationToken cancellationToken)
    {
        try
        {
            Response result = await _service.CreateAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (ConflictException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Update(int id, UpdateRequest request, CancellationToken cancellationToken)
    {
        try
        {
            Response result = await _service.UpdateAsync(id, request, cancellationToken);
            return Ok(result);
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ConflictException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
}
