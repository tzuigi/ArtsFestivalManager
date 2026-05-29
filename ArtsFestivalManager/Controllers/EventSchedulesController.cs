using ArtsFestivalManager.DTOs;
using ArtsFestivalManager.Mappings;
using ArtsFestivalManager.Repositories;
using ArtsFestivalManager.Services;
using ArtsFestivalManager.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ArtsFestivalManager.Controllers;

[ApiController]
[Route("api/event-schedules")]
public class EventSchedulesController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEventScheduleService _service;

    public EventSchedulesController(IUnitOfWork unitOfWork, IEventScheduleService service)
    {
        _unitOfWork = unitOfWork;
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<EventScheduleDto>>> GetAll([FromQuery] DateTime? date, CancellationToken cancellationToken)
    {
        var query = _unitOfWork.EventSchedules.Query()
            .Include(s => s.Event)
            .Include(s => s.Stage!.Venue)
            .Include(s => s.Reservations)
            .AsQueryable();

        if (date.HasValue)
        {
            var day = DateTimeUtilities.AsUtc(date.Value.Date);
            var nextDay = day.AddDays(1);
            query = query.Where(s => s.StartDateTime < nextDay && s.EndDateTime > day);
        }

        var items = await query.OrderBy(s => s.StartDateTime).ToListAsync(cancellationToken);
        return items.Select(s => s.ToDto()).ToList();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<EventScheduleDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var item = await _unitOfWork.EventSchedules.Query()
            .Include(s => s.Event)
            .Include(s => s.Stage!.Venue)
            .Include(s => s.Reservations)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

        return item == null ? NotFound() : item.ToDto();
    }

    [Authorize(Roles = "Admin,Organizer")]
    [HttpPost]
    public async Task<ActionResult<EventScheduleDto>> Create(CreateScheduleDto dto, CancellationToken cancellationToken)
    {
        var created = await _service.CreateAsync(dto, cancellationToken);
        var loaded = await Load(created.Id, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, loaded.ToDto());
    }

    [Authorize(Roles = "Admin,Organizer")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<EventScheduleDto>> Update(int id, UpdateScheduleDto dto, CancellationToken cancellationToken)
    {
        await _service.UpdateAsync(id, dto, cancellationToken);
        var loaded = await Load(id, cancellationToken);
        return loaded.ToDto();
    }

    [Authorize(Roles = "Admin,Organizer")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await _service.DeleteAsync(id, cancellationToken);
        return NoContent();
    }

    private async Task<ArtsFestivalManager.Models.EventSchedule> Load(int id, CancellationToken cancellationToken)
        => await _unitOfWork.EventSchedules.Query()
               .Include(s => s.Event)
               .Include(s => s.Stage!.Venue)
               .Include(s => s.Reservations)
               .FirstAsync(s => s.Id == id, cancellationToken);
}
