using ArtsFestivalManager.DTOs;
using ArtsFestivalManager.Models;
using ArtsFestivalManager.Repositories;
using ArtsFestivalManager.Utilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace ArtsFestivalManager.Services;

public interface IEventScheduleService
{
    Task<EventSchedule> CreateAsync(CreateScheduleDto dto, CancellationToken cancellationToken = default);
    Task<EventSchedule> UpdateAsync(int id, UpdateScheduleDto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}

public class EventScheduleService : IEventScheduleService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<EventScheduleService> _logger;

    public EventScheduleService(IUnitOfWork unitOfWork, ILogger<EventScheduleService>? logger = null)
    {
        _unitOfWork = unitOfWork;
        _logger = logger ?? NullLogger<EventScheduleService>.Instance;
    }

    public async Task<EventSchedule> CreateAsync(CreateScheduleDto dto, CancellationToken cancellationToken = default)
    {
        var schedule = new EventSchedule
        {
            EventId = dto.EventId,
            StageId = dto.StageId,
            StartDateTime = DateTimeUtilities.AsUtc(dto.StartDateTime),
            EndDateTime = DateTimeUtilities.AsUtc(dto.EndDateTime),
            IsAllDay = dto.IsAllDay,
            Price = dto.Price,
            CapacityLimit = dto.CapacityLimit,
            Notes = dto.Notes
        };

        await ValidateAsync(schedule, null, cancellationToken);
        await _unitOfWork.EventSchedules.AddAsync(schedule, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        _logger.LogInformation(
            "Created schedule {ScheduleId} for event {EventId} on stage {StageId}",
            schedule.Id,
            schedule.EventId,
            schedule.StageId);
        return schedule;
    }

    public async Task<EventSchedule> UpdateAsync(int id, UpdateScheduleDto dto, CancellationToken cancellationToken = default)
    {
        var schedule = await _unitOfWork.EventSchedules.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException("Programarea nu a fost gasita.");

        schedule.StageId = dto.StageId;
        schedule.StartDateTime = DateTimeUtilities.AsUtc(dto.StartDateTime);
        schedule.EndDateTime = DateTimeUtilities.AsUtc(dto.EndDateTime);
        schedule.IsAllDay = dto.IsAllDay;
        schedule.Price = dto.Price;
        schedule.CapacityLimit = dto.CapacityLimit;
        schedule.Notes = dto.Notes;

        await ValidateAsync(schedule, id, cancellationToken);
        _unitOfWork.EventSchedules.Update(schedule);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Updated schedule {ScheduleId}", schedule.Id);
        return schedule;
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var schedule = await _unitOfWork.EventSchedules.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException("Programarea nu a fost gasita.");

        _unitOfWork.EventSchedules.Delete(schedule);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Deleted schedule {ScheduleId}", id);
    }

    private async Task ValidateAsync(EventSchedule schedule, int? currentId, CancellationToken cancellationToken)
    {
        if (schedule.EndDateTime <= schedule.StartDateTime)
            throw new ArgumentException("Data de final trebuie sa fie dupa data de inceput.");

        if (schedule.Price < 0)
            throw new ArgumentException("Pretul nu poate fi negativ.");

        if (schedule.CapacityLimit is <= 0)
            throw new ArgumentException("Limita de ocupare trebuie sa fie mai mare decat 0.");

        if (!await _unitOfWork.Events.Query().AnyAsync(e => e.Id == schedule.EventId, cancellationToken))
            throw new KeyNotFoundException("Evenimentul nu a fost gasit.");

        var stage = await _unitOfWork.Stages.Query().FirstOrDefaultAsync(s => s.Id == schedule.StageId, cancellationToken)
            ?? throw new KeyNotFoundException("Scena nu a fost gasita.");

        if (schedule.CapacityLimit > stage.Capacity)
            throw new ArgumentException("Limita de ocupare nu poate depasi capacitatea scenei.");

        var overlappingStage = await _unitOfWork.EventSchedules.Query()
            .AnyAsync(existing =>
                existing.Id != currentId &&
                existing.StageId == schedule.StageId &&
                existing.StartDateTime < schedule.EndDateTime &&
                existing.EndDateTime > schedule.StartDateTime,
                cancellationToken);

        if (overlappingStage)
        {
            _logger.LogWarning(
                "Rejected schedule for stage {StageId}: interval {StartDateTime:o}-{EndDateTime:o} overlaps an existing schedule",
                schedule.StageId,
                schedule.StartDateTime,
                schedule.EndDateTime);
            throw new InvalidOperationException("Scena este deja ocupata in intervalul ales.");
        }

        var overlappingSameEventDifferentStage = await _unitOfWork.EventSchedules.Query()
            .AnyAsync(existing =>
                existing.Id != currentId &&
                existing.EventId == schedule.EventId &&
                existing.StageId != schedule.StageId &&
                existing.StartDateTime < schedule.EndDateTime &&
                existing.EndDateTime > schedule.StartDateTime,
                cancellationToken);

        if (overlappingSameEventDifferentStage)
        {
            _logger.LogWarning(
                "Rejected schedule for event {EventId}: simultaneous schedule in a different stage",
                schedule.EventId);
            throw new InvalidOperationException("Acelasi eveniment este deja programat simultan in alta locatie.");
        }
    }
}
