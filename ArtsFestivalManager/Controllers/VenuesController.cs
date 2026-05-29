using ArtsFestivalManager.DTOs;
using ArtsFestivalManager.Mappings;
using ArtsFestivalManager.Models;
using ArtsFestivalManager.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ArtsFestivalManager.Controllers;

[ApiController]
[Route("api/venues")]
public class VenuesController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public VenuesController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    [HttpGet]
    public async Task<ActionResult<List<VenueDto>>> GetAll(CancellationToken cancellationToken)
    {
        var venues = await _unitOfWork.Venues.Query()
            .Include(v => v.Stages)
            .OrderBy(v => v.Name)
            .ToListAsync(cancellationToken);
        return venues.Select(v => v.ToDto()).ToList();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<VenueDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var venue = await _unitOfWork.Venues.Query()
            .Include(v => v.Stages)
            .FirstOrDefaultAsync(v => v.Id == id, cancellationToken);

        return venue == null ? NotFound() : venue.ToDto();
    }

    [HttpGet("{id:int}/stages")]
    public async Task<ActionResult<List<StageDto>>> GetStages(int id, CancellationToken cancellationToken)
    {
        var stages = await _unitOfWork.Stages.Query()
            .Include(s => s.Venue)
            .Where(s => s.VenueId == id)
            .OrderBy(s => s.Name)
            .ToListAsync(cancellationToken);
        return stages.Select(s => s.ToDto()).ToList();
    }

    [Authorize(Roles = "Admin,Organizer")]
    [HttpPost]
    public async Task<ActionResult<VenueDto>> Create(CreateVenueDto dto, CancellationToken cancellationToken)
    {
        var venue = new Venue { Name = dto.Name, Address = dto.Address, City = dto.City, TotalCapacity = dto.TotalCapacity };
        await _unitOfWork.Venues.AddAsync(venue, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = venue.Id }, venue.ToDto());
    }

    [Authorize(Roles = "Admin,Organizer")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<VenueDto>> Update(int id, CreateVenueDto dto, CancellationToken cancellationToken)
    {
        var venue = await _unitOfWork.Venues.Query().Include(v => v.Stages).FirstOrDefaultAsync(v => v.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException("Locatia nu a fost gasita.");
        venue.Name = dto.Name;
        venue.Address = dto.Address;
        venue.City = dto.City;
        venue.TotalCapacity = dto.TotalCapacity;
        _unitOfWork.Venues.Update(venue);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return venue.ToDto();
    }

    [Authorize(Roles = "Admin,Organizer")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var venue = await _unitOfWork.Venues.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException("Locatia nu a fost gasita.");
        _unitOfWork.Venues.Delete(venue);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return NoContent();
    }
}
