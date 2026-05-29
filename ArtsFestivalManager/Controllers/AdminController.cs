using ArtsFestivalManager.DTOs;
using ArtsFestivalManager.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArtsFestivalManager.Controllers;

[ApiController]
[Authorize(Roles = "Admin,Organizer")]
[Route("api/admin")]
public class AdminController : ControllerBase
{
    private readonly IAdminEventService _adminEventService;

    public AdminController(IAdminEventService adminEventService)
    {
        _adminEventService = adminEventService;
    }

    [HttpGet("dashboard")]
    public async Task<ActionResult<AdminDashboardDto>> Dashboard(CancellationToken cancellationToken)
        => await _adminEventService.GetDashboardAsync(cancellationToken);

    [HttpGet("events/{id:int}")]
    public async Task<ActionResult<AdminEventDetailDto>> GetEvent(int id, CancellationToken cancellationToken)
        => await _adminEventService.GetByIdAsync(id, cancellationToken);

    [HttpPost("events")]
    public async Task<ActionResult<AdminEventDetailDto>> CreateEvent(CreateEventDto dto, CancellationToken cancellationToken)
    {
        var created = await _adminEventService.CreateAsync(dto, cancellationToken);
        var detail = await _adminEventService.GetByIdAsync(created.Id, cancellationToken);
        return CreatedAtAction(nameof(GetEvent), new { id = created.Id }, detail);
    }

    [HttpPut("events/{id:int}")]
    public async Task<ActionResult<AdminEventDetailDto>> UpdateEvent(int id, UpdateEventDto dto, CancellationToken cancellationToken)
    {
        await _adminEventService.UpdateAsync(id, dto, cancellationToken);
        return await _adminEventService.GetByIdAsync(id, cancellationToken);
    }

    [HttpDelete("events/{id:int}")]
    public async Task<IActionResult> DeleteEvent(int id, CancellationToken cancellationToken)
    {
        await _adminEventService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
