using System.Security.Claims;
using ArtsFestivalManager.DTOs;
using ArtsFestivalManager.Mappings;
using ArtsFestivalManager.Repositories;
using ArtsFestivalManager.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ArtsFestivalManager.Controllers;

[ApiController]
[Route("api/ticket-passes")]
[Authorize]
public class TicketPassesController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITicketPassService _service;

    public TicketPassesController(IUnitOfWork unitOfWork, ITicketPassService service)
    {
        _unitOfWork = unitOfWork;
        _service = service;
    }

    [HttpGet("me")]
    public async Task<ActionResult<List<TicketPassDto>>> GetMine(CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var passes = await _unitOfWork.TicketPasses.Query()
            .Where(p => p.UserId == userId)
            .OrderByDescending(p => p.PurchasedAt)
            .ToListAsync(cancellationToken);
        return passes.Select(p => p.ToDto()).ToList();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TicketPassDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var pass = await _unitOfWork.TicketPasses.GetByIdAsync(id, cancellationToken);

        if (pass == null)
            return NotFound();

        if (pass.UserId != userId && !User.IsInRole("Admin") && !User.IsInRole("Organizer"))
            return Forbid();

        return pass.ToDto();
    }

    [HttpPost("purchase")]
    public async Task<ActionResult<TicketPassDto>> Purchase(PurchasePassDto dto, CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var pass = await _service.PurchaseAsync(userId, dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = pass.Id }, pass.ToDto());
    }
}
