using ArtsFestivalManager.DTOs;
using ArtsFestivalManager.Mappings;
using ArtsFestivalManager.Models;
using ArtsFestivalManager.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ArtsFestivalManager.Controllers;

[ApiController]
[Route("api/artists")]
public class ArtistsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public ArtistsController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    [HttpGet]
    public async Task<ActionResult<List<ArtistDto>>> GetAll(CancellationToken cancellationToken)
        => (await _unitOfWork.Artists.Query().OrderBy(a => a.Name).ToListAsync(cancellationToken))
            .Select(a => a.ToDto())
            .ToList();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ArtistDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var artist = await _unitOfWork.Artists.GetByIdAsync(id, cancellationToken);
        return artist == null ? NotFound() : artist.ToDto();
    }

    [Authorize(Roles = "Admin,Organizer")]
    [HttpPost]
    public async Task<ActionResult<ArtistDto>> Create(CreateArtistDto dto, CancellationToken cancellationToken)
    {
        var artist = new Artist { Name = dto.Name, Profession = dto.Profession, CountryCode = dto.CountryCode.ToUpperInvariant(), Bio = dto.Bio };
        await _unitOfWork.Artists.AddAsync(artist, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = artist.Id }, artist.ToDto());
    }

    [Authorize(Roles = "Admin,Organizer")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<ArtistDto>> Update(int id, CreateArtistDto dto, CancellationToken cancellationToken)
    {
        var artist = await _unitOfWork.Artists.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException("Artistul nu a fost gasit.");
        artist.Name = dto.Name;
        artist.Profession = dto.Profession;
        artist.CountryCode = dto.CountryCode.ToUpperInvariant();
        artist.Bio = dto.Bio;
        _unitOfWork.Artists.Update(artist);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return artist.ToDto();
    }

    [Authorize(Roles = "Admin,Organizer")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var artist = await _unitOfWork.Artists.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException("Artistul nu a fost gasit.");
        _unitOfWork.Artists.Delete(artist);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return NoContent();
    }
}
