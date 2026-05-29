using ArtsFestivalManager.DTOs;
using ArtsFestivalManager.Mappings;
using ArtsFestivalManager.Models;
using ArtsFestivalManager.Repositories;
using ArtsFestivalManager.Services;
using ArtsFestivalManager.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ArtsFestivalManager.Controllers;

[ApiController]
[Route("api/events")]
public class EventsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEventAccessService _eventAccessService;
    private readonly IAdminEventService _adminEventService;

    public EventsController(
        IUnitOfWork unitOfWork,
        IEventAccessService eventAccessService,
        IAdminEventService adminEventService)
    {
        _unitOfWork = unitOfWork;
        _eventAccessService = eventAccessService;
        _adminEventService = adminEventService;
    }

    [HttpGet]
    public async Task<ActionResult<List<EventSummaryDto>>> GetAll(
        [FromQuery] int? editionId,
        [FromQuery] int? sectionId,
        [FromQuery] int? categoryId,
        [FromQuery] DateTime? date,
        [FromQuery] string? q,
        CancellationToken cancellationToken)
    {
        var query = EventDetailsQuery();

        if (!User.IsInRole("Admin") && !User.IsInRole("Organizer"))
            query = query.Where(e => e.IsPublished);

        if (editionId.HasValue)
            query = query.Where(e => e.FestivalEditionId == editionId);
        if (sectionId.HasValue)
            query = query.Where(e => e.FestivalSectionId == sectionId);
        if (categoryId.HasValue)
            query = query.Where(e => e.EventCategoryId == categoryId);
        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(e => e.Title.ToLower().Contains(q.ToLower()));
        if (date.HasValue)
        {
            var day = DateTimeUtilities.AsUtc(date.Value.Date);
            var nextDay = day.AddDays(1);
            query = query.Where(e => e.Schedules.Any(s => s.StartDateTime < nextDay && s.EndDateTime > day));
        }

        var events = await query
            .OrderBy(e => e.Schedules.Min(s => (DateTime?)s.StartDateTime) ?? DateTime.MaxValue)
            .ThenBy(e => e.Title)
            .ToListAsync(cancellationToken);

        return events.Select(e => e.ToSummaryDto()).ToList();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<EventDetailDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var item = await EventDetailsQuery().FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (item == null)
            return NotFound();

        if (!item.IsPublished && !User.IsInRole("Admin") && !User.IsInRole("Organizer"))
            return NotFound();

        return item.ToDetailDto();
    }

    [HttpGet("{id:int}/access")]
    public async Task<ActionResult<EventAccessDto>> GetAccess(int id, CancellationToken cancellationToken)
    {
        var eventEntity = await _unitOfWork.Events.GetByIdAsync(id, cancellationToken);
        if (eventEntity == null)
            return NotFound();

        if (!eventEntity.IsPublished && !User.IsInRole("Admin") && !User.IsInRole("Organizer"))
            return NotFound();

        var userId = User.Identity?.IsAuthenticated == true
            ? User.FindFirstValue(ClaimTypes.NameIdentifier)
            : null;

        var access = await _eventAccessService.GetEventAccessAsync(id, userId, cancellationToken);
        return access;
    }

    [Authorize(Roles = "Admin,Organizer")]
    [HttpPost]
    public async Task<ActionResult<EventDetailDto>> Create(CreateEventDto dto, CancellationToken cancellationToken)
    {
        var item = await _adminEventService.CreateAsync(dto, cancellationToken);
        var created = await EventDetailsQuery().FirstAsync(e => e.Id == item.Id, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created.ToDetailDto());
    }

    [Authorize(Roles = "Admin,Organizer")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<EventDetailDto>> Update(int id, UpdateEventDto dto, CancellationToken cancellationToken)
    {
        await _adminEventService.UpdateAsync(id, dto, cancellationToken);
        var updated = await EventDetailsQuery().FirstAsync(e => e.Id == id, cancellationToken);
        return updated.ToDetailDto();
    }

    [Authorize(Roles = "Admin,Organizer")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await _adminEventService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }

    private IQueryable<Event> EventDetailsQuery() => _unitOfWork.Events.Query()
        .Include(e => e.EventCategory)
        .Include(e => e.FestivalSection)
        .Include(e => e.Schedules)
            .ThenInclude(s => s.Stage)
                .ThenInclude(s => s!.Venue)
        .Include(e => e.Schedules)
            .ThenInclude(s => s.Reservations)
        .Include(e => e.EventArtists)
            .ThenInclude(ea => ea.Artist);
}
