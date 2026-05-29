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
[Route("api/reservations")]
[Authorize]
public class ReservationsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IReservationService _service;

    public ReservationsController(IUnitOfWork unitOfWork, IReservationService service)
    {
        _unitOfWork = unitOfWork;
        _service = service;
    }

    [HttpGet("me")]
    public async Task<ActionResult<List<ReservationDto>>> GetMine(CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var reservations = await ReservationQuery()
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.ReservedAt)
            .ToListAsync(cancellationToken);

        return reservations.Select(r => r.ToDto()).ToList();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ReservationDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var reservation = await ReservationQuery().FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

        if (reservation == null)
            return NotFound();

        if (reservation.UserId != userId && !User.IsInRole("Admin") && !User.IsInRole("Organizer"))
            return Forbid();

        return reservation.ToDto();
    }

    [HttpPost]
    public async Task<ActionResult<ReservationDto>> Create(CreateReservationDto dto, CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var reservation = await _service.CreateAsync(userId, dto, cancellationToken);
        var loaded = await ReservationQuery().FirstAsync(r => r.Id == reservation.Id, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = reservation.Id }, loaded.ToDto());
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Cancel(int id, CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var isAdmin = User.IsInRole("Admin") || User.IsInRole("Organizer");
        await _service.CancelAsync(userId, id, isAdmin, cancellationToken);
        return NoContent();
    }

    [Authorize(Roles = "Admin,Organizer")]
    [HttpGet]
    public async Task<ActionResult<List<ReservationDto>>> GetAll(CancellationToken cancellationToken)
    {
        var reservations = await ReservationQuery()
            .OrderByDescending(r => r.ReservedAt)
            .ToListAsync(cancellationToken);
        return reservations.Select(r => r.ToDto()).ToList();
    }

    private IQueryable<ArtsFestivalManager.Models.Reservation> ReservationQuery()
        => _unitOfWork.Reservations.Query()
            .Include(r => r.EventSchedule!.Event)
            .Include(r => r.EventSchedule!.Stage!.Venue);
}
