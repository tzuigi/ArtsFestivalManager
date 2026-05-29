using ArtsFestivalManager.DTOs;
using ArtsFestivalManager.Mappings;
using ArtsFestivalManager.Models;
using ArtsFestivalManager.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ArtsFestivalManager.Controllers;

[ApiController]
[Route("api/stages")]
[Authorize(Roles = "Admin,Organizer")]
public class StagesController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public StagesController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<List<StageDto>>> GetAll(CancellationToken cancellationToken)
    {
        var stages = await _unitOfWork.Stages.Query()
            .Include(s => s.Venue)
            .OrderBy(s => s.Venue!.Name)
            .ThenBy(s => s.Name)
            .ToListAsync(cancellationToken);
        return stages.Select(s => s.ToDto()).ToList();
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<StageDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var stage = await _unitOfWork.Stages.Query()
            .Include(s => s.Venue)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

        return stage == null ? NotFound() : stage.ToDto();
    }

    [HttpPost]
    public async Task<ActionResult<StageDto>> Create(CreateStageDto dto, CancellationToken cancellationToken)
    {
        var stage = new Stage { Name = dto.Name, VenueId = dto.VenueId, Capacity = dto.Capacity };
        await _unitOfWork.Stages.AddAsync(stage, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        var loaded = await _unitOfWork.Stages.Query().Include(s => s.Venue).FirstAsync(s => s.Id == stage.Id, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = stage.Id }, loaded.ToDto());
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<StageDto>> Update(int id, CreateStageDto dto, CancellationToken cancellationToken)
    {
        var stage = await _unitOfWork.Stages.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException("Scena nu a fost gasita.");
        stage.Name = dto.Name;
        stage.VenueId = dto.VenueId;
        stage.Capacity = dto.Capacity;
        _unitOfWork.Stages.Update(stage);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        var loaded = await _unitOfWork.Stages.Query().Include(s => s.Venue).FirstAsync(s => s.Id == id, cancellationToken);
        return loaded.ToDto();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var stage = await _unitOfWork.Stages.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException("Scena nu a fost gasita.");
        _unitOfWork.Stages.Delete(stage);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return NoContent();
    }
}
