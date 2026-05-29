using ArtsFestivalManager.DTOs;
using ArtsFestivalManager.Mappings;
using ArtsFestivalManager.Models;
using ArtsFestivalManager.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ArtsFestivalManager.Controllers;

[ApiController]
[Route("api/sponsors")]
public class SponsorsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public SponsorsController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    [HttpGet]
    public async Task<ActionResult<List<SponsorDto>>> GetAll(CancellationToken cancellationToken)
        => (await _unitOfWork.Sponsors.Query().OrderBy(s => s.Category).ThenBy(s => s.Name).ToListAsync(cancellationToken))
            .Select(s => s.ToDto())
            .ToList();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<SponsorDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var sponsor = await _unitOfWork.Sponsors.GetByIdAsync(id, cancellationToken);
        return sponsor == null ? NotFound() : sponsor.ToDto();
    }

    [Authorize(Roles = "Admin,Organizer")]
    [HttpPost]
    public async Task<ActionResult<SponsorDto>> Create(CreateSponsorDto dto, CancellationToken cancellationToken)
    {
        var sponsor = new Sponsor
        {
            Name = dto.Name,
            Category = dto.Category,
            ContactName = dto.ContactName,
            ContactEmail = dto.ContactEmail,
            LogoUrl = dto.LogoUrl,
            WebsiteUrl = dto.WebsiteUrl
        };
        await _unitOfWork.Sponsors.AddAsync(sponsor, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = sponsor.Id }, sponsor.ToDto());
    }

    [Authorize(Roles = "Admin,Organizer")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<SponsorDto>> Update(int id, CreateSponsorDto dto, CancellationToken cancellationToken)
    {
        var sponsor = await _unitOfWork.Sponsors.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException("Sponsorul nu a fost gasit.");
        sponsor.Name = dto.Name;
        sponsor.Category = dto.Category;
        sponsor.ContactName = dto.ContactName;
        sponsor.ContactEmail = dto.ContactEmail;
        sponsor.LogoUrl = dto.LogoUrl;
        sponsor.WebsiteUrl = dto.WebsiteUrl;
        _unitOfWork.Sponsors.Update(sponsor);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return sponsor.ToDto();
    }

    [Authorize(Roles = "Admin,Organizer")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var sponsor = await _unitOfWork.Sponsors.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException("Sponsorul nu a fost gasit.");
        _unitOfWork.Sponsors.Delete(sponsor);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return NoContent();
    }
}
