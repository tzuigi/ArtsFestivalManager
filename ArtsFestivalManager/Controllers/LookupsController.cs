using ArtsFestivalManager.DTOs;
using ArtsFestivalManager.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ArtsFestivalManager.Controllers;

[ApiController]
[Route("api/lookups")]
public class LookupsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public LookupsController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    [HttpGet("editions")]
    public async Task<ActionResult<List<LookupDto>>> Editions(CancellationToken cancellationToken)
        => await _unitOfWork.FestivalEditions.Query()
            .OrderByDescending(e => e.Year)
            .Select(e => new LookupDto(e.Id, e.Name, e.Name))
            .ToListAsync(cancellationToken);

    [HttpGet("sections")]
    public async Task<ActionResult<List<LookupDto>>> Sections(CancellationToken cancellationToken)
        => await _unitOfWork.FestivalSections.Query()
            .OrderBy(s => s.NameRo)
            .Select(s => new LookupDto(s.Id, s.NameRo, s.NameEn))
            .ToListAsync(cancellationToken);

    [HttpGet("categories")]
    public async Task<ActionResult<List<LookupDto>>> Categories(CancellationToken cancellationToken)
        => await _unitOfWork.EventCategories.Query()
            .OrderBy(c => c.NameRo)
            .Select(c => new LookupDto(c.Id, c.NameRo, c.NameEn))
            .ToListAsync(cancellationToken);
}
