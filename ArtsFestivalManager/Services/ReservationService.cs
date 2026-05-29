using ArtsFestivalManager.DTOs;
using ArtsFestivalManager.Models;
using ArtsFestivalManager.Repositories;
using ArtsFestivalManager.Utilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace ArtsFestivalManager.Services;

public interface IReservationService
{
    Task<Reservation> CreateAsync(string userId, CreateReservationDto dto, CancellationToken cancellationToken = default);
    Task CancelAsync(string userId, int reservationId, bool isAdmin, CancellationToken cancellationToken = default);
}

public class ReservationService : IReservationService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEventAccessService _eventAccessService;
    private readonly ILogger<ReservationService> _logger;

    public ReservationService(
        IUnitOfWork unitOfWork,
        IEventAccessService? eventAccessService = null,
        ILogger<ReservationService>? logger = null)
    {
        _unitOfWork = unitOfWork;
        _eventAccessService = eventAccessService ?? new EventAccessService(unitOfWork);
        _logger = logger ?? NullLogger<ReservationService>.Instance;
    }

    public async Task<Reservation> CreateAsync(string userId, CreateReservationDto dto, CancellationToken cancellationToken = default)
    {
        var schedule = await _unitOfWork.EventSchedules.Query()
            .Include(s => s.Event)
            .Include(s => s.Stage)
            .FirstOrDefaultAsync(s => s.Id == dto.EventScheduleId, cancellationToken)
            ?? throw new KeyNotFoundException("Programarea nu a fost gasita.");

        if (schedule.Event?.IsPublished != true)
            throw new InvalidOperationException("Evenimentul nu este publicat.");

        var access = await _eventAccessService.GetScheduleAccessAsync(schedule.Id, userId, cancellationToken);
        if (access.IsClosed)
            throw new InvalidOperationException("Programarea este inchisa.");

        if (access.ExistingReservationId.HasValue)
            throw new InvalidOperationException("Exista deja o rezervare activa pentru aceasta programare.");

        if (!access.ReservationRequired)
            throw new InvalidOperationException("Pentru aceasta programare nu este necesara rezervare.");

        if (access.IsSoldOut || access.RemainingQuantity <= 0)
            throw new InvalidOperationException("Eveniment complet.");

        if (dto.Quantity < 1 || dto.Quantity > access.MaxQuantityPerUser)
            throw new InvalidOperationException($"Poti rezerva intre 1 si {access.MaxQuantityPerUser} locuri pentru aceasta programare.");

        TicketPass? pass = null;
        if (schedule.Event.RequiresTicket)
        {
            if (dto.Quantity != 1)
                throw new InvalidOperationException("Evenimentele cu abonament permit o singura rezervare per utilizator.");

            if (access.EligiblePassIds.Count == 0)
                throw new InvalidOperationException("Nu ai abonament valid pentru aceasta programare.");

            if (dto.TicketPassId.HasValue)
            {
                if (!access.EligiblePassIds.Contains(dto.TicketPassId.Value))
                    throw new InvalidOperationException("Abonamentul selectat nu este valid pentru aceasta programare.");

                pass = await _unitOfWork.TicketPasses.GetByIdAsync(dto.TicketPassId.Value, cancellationToken)
                    ?? throw new KeyNotFoundException("Abonamentul nu a fost gasit.");
            }
            else
            {
                var firstPassId = access.EligiblePassIds[0];
                pass = await _unitOfWork.TicketPasses.GetByIdAsync(firstPassId, cancellationToken)
                    ?? throw new KeyNotFoundException("Abonamentul nu a fost gasit.");
            }
        }

        var reservedQuantity = await _unitOfWork.Reservations.Query()
            .Where(r => r.EventScheduleId == dto.EventScheduleId && r.Status == "Confirmed")
            .SumAsync(r => r.Quantity, cancellationToken);
        var capacity = EventAccessRules.EffectiveCapacity(schedule);
        if (capacity <= 0 || reservedQuantity + dto.Quantity > capacity)
            throw new InvalidOperationException("Eveniment complet.");

        var reservation = new Reservation
        {
            UserId = userId,
            EventScheduleId = schedule.Id,
            TicketPassId = pass?.Id,
            Quantity = dto.Quantity,
            Status = "Confirmed",
            ReservedAt = DateTime.UtcNow
        };

        await _unitOfWork.Reservations.AddAsync(reservation, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        _logger.LogInformation(
            "Created reservation {ReservationId} for user {UserId} and schedule {ScheduleId}",
            reservation.Id,
            userId,
            schedule.Id);
        return reservation;
    }

    public async Task CancelAsync(string userId, int reservationId, bool isAdmin, CancellationToken cancellationToken = default)
    {
        var reservation = await _unitOfWork.Reservations.GetByIdAsync(reservationId, cancellationToken)
            ?? throw new KeyNotFoundException("Rezervarea nu a fost gasita.");

        if (!isAdmin && reservation.UserId != userId)
            throw new UnauthorizedAccessException();

        reservation.Status = "Cancelled";
        reservation.CancelledAt = DateTime.UtcNow;
        _unitOfWork.Reservations.Update(reservation);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Cancelled reservation {ReservationId} by user {UserId}", reservationId, userId);
    }
}
