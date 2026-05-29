using ArtsFestivalManager.DTOs;
using ArtsFestivalManager.Repositories;
using ArtsFestivalManager.Utilities;
using Microsoft.EntityFrameworkCore;

namespace ArtsFestivalManager.Services;

public static class EventAccessStates
{
    public const string FreeWalkIn = "FREE_WALKIN";
    public const string FreeRsvpOpen = "FREE_RSVP_OPEN";
    public const string FreeSoldOut = "FREE_SOLD_OUT";
    public const string PassMissing = "PASS_MISSING";
    public const string PassWalkIn = "PASS_WALKIN";
    public const string PassReserveOpen = "PASS_RESERVE_OPEN";
    public const string PassSoldOut = "PASS_SOLD_OUT";
    public const string AlreadyReserved = "ALREADY_RESERVED";
    public const string Closed = "CLOSED";
    public const string LoginRequired = "LOGIN_REQUIRED";
}

public interface IEventAccessService
{
    Task<EventAccessDto> GetEventAccessAsync(int eventId, string? userId, CancellationToken cancellationToken = default);
    Task<ScheduleAccessDto> GetScheduleAccessAsync(int scheduleId, string? userId, CancellationToken cancellationToken = default);
}

public class EventAccessService : IEventAccessService
{
    private readonly IUnitOfWork _unitOfWork;

    public EventAccessService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<EventAccessDto> GetEventAccessAsync(int eventId, string? userId, CancellationToken cancellationToken = default)
    {
        var ev = await _unitOfWork.Events.Query()
            .Include(e => e.Schedules)
                .ThenInclude(s => s.Stage)
            .Include(e => e.Schedules)
                .ThenInclude(s => s.Reservations)
            .FirstOrDefaultAsync(e => e.Id == eventId, cancellationToken)
            ?? throw new KeyNotFoundException("Evenimentul nu a fost gasit.");

        var scheduleIds = ev.Schedules.Select(s => s.Id).ToHashSet();
        var userReservationsBySchedule = await LoadUserReservationsByScheduleAsync(userId, scheduleIds, cancellationToken);
        var userPasses = await LoadUserPassesAsync(userId, cancellationToken);
        var reservationRequiredByStage = BuildReservationRequiredByStage(ev.Schedules);
        var nowUtc = DateTime.UtcNow;

        var schedules = ev.Schedules
            .OrderBy(s => s.StartDateTime)
            .Select(schedule => BuildScheduleState(ev, schedule, userId, userReservationsBySchedule, userPasses, reservationRequiredByStage, nowUtc))
            .ToList();

        return new EventAccessDto(
            ev.Id,
            !string.IsNullOrWhiteSpace(userId),
            ev.RequiresTicket,
            schedules);
    }

    public async Task<ScheduleAccessDto> GetScheduleAccessAsync(int scheduleId, string? userId, CancellationToken cancellationToken = default)
    {
        var schedule = await _unitOfWork.EventSchedules.Query()
            .Include(s => s.Event)
            .FirstOrDefaultAsync(s => s.Id == scheduleId, cancellationToken)
            ?? throw new KeyNotFoundException("Programarea nu a fost gasita.");

        var eventAccess = await GetEventAccessAsync(schedule.EventId, userId, cancellationToken);
        return eventAccess.Schedules.FirstOrDefault(item => item.EventScheduleId == scheduleId)
            ?? throw new KeyNotFoundException("Accesul pentru programare nu a fost gasit.");
    }

    private async Task<Dictionary<int, ArtsFestivalManager.Models.Reservation>> LoadUserReservationsByScheduleAsync(
        string? userId,
        HashSet<int> scheduleIds,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(userId) || scheduleIds.Count == 0)
            return new Dictionary<int, ArtsFestivalManager.Models.Reservation>();

        var reservations = await _unitOfWork.Reservations.Query()
            .Where(r => r.UserId == userId &&
                        r.Status == "Confirmed" &&
                        scheduleIds.Contains(r.EventScheduleId))
            .OrderByDescending(r => r.ReservedAt)
            .ToListAsync(cancellationToken);

        return reservations
            .GroupBy(r => r.EventScheduleId)
            .ToDictionary(group => group.Key, group => group.First());
    }

    private async Task<List<ArtsFestivalManager.Models.TicketPass>> LoadUserPassesAsync(
        string? userId,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(userId))
            return [];

        return await _unitOfWork.TicketPasses.Query()
            .Where(p => p.UserId == userId && p.Status == "Confirmed")
            .OrderByDescending(p => p.PurchasedAt)
            .ToListAsync(cancellationToken);
    }

    private static ScheduleAccessDto BuildScheduleState(
        ArtsFestivalManager.Models.Event ev,
        ArtsFestivalManager.Models.EventSchedule schedule,
        string? userId,
        IReadOnlyDictionary<int, ArtsFestivalManager.Models.Reservation> userReservationsBySchedule,
        IReadOnlyCollection<ArtsFestivalManager.Models.TicketPass> userPasses,
        IReadOnlyDictionary<int, bool> reservationRequiredByStage,
        DateTime nowUtc)
    {
        var reservationRequired = reservationRequiredByStage.TryGetValue(schedule.StageId, out var value)
            ? value
            : EventAccessRules.IsReservationRequired(schedule);
        var reservedQuantity = schedule.Reservations.Where(r => r.Status == "Confirmed").Sum(r => r.Quantity);
        var capacity = EventAccessRules.EffectiveCapacity(schedule);
        var remainingQuantity = reservationRequired ? Math.Max(0, capacity - reservedQuantity) : int.MaxValue;
        var maxQuantity = EventAccessRules.MaxQuantityPerUser(ev);
        userReservationsBySchedule.TryGetValue(schedule.Id, out var existingReservation);

        var eligiblePassIds = string.IsNullOrWhiteSpace(userId)
            ? []
            : userPasses
                .Where(pass => EventAccessRules.PassCoversSchedule(pass, userId, schedule))
                .Select(pass => pass.Id)
                .ToList();

        var isClosed = EventAccessRules.IsClosed(schedule, nowUtc);
        var isSoldOut = reservationRequired && capacity > 0 && reservedQuantity >= capacity;
        var isAuthenticated = !string.IsNullOrWhiteSpace(userId);
        var hasEligiblePass = eligiblePassIds.Count > 0;

        var state = ResolveState(
            requiresPass: ev.RequiresTicket,
            reservationRequired: reservationRequired,
            isAuthenticated: isAuthenticated,
            hasEligiblePass: hasEligiblePass,
            isClosed: isClosed,
            isSoldOut: isSoldOut,
            hasExistingReservation: existingReservation != null);

        return new ScheduleAccessDto(
            schedule.Id,
            state,
            reservationRequired,
            isSoldOut,
            isClosed,
            capacity,
            reservedQuantity,
            remainingQuantity,
            maxQuantity,
            existingReservation?.Id,
            existingReservation?.Quantity ?? 0,
            eligiblePassIds);
    }

    private static Dictionary<int, bool> BuildReservationRequiredByStage(
        IEnumerable<ArtsFestivalManager.Models.EventSchedule> schedules)
    {
        return schedules
            .GroupBy(schedule => schedule.StageId)
            .ToDictionary(
                group => group.Key,
                group =>
                {
                    var capacity = group.Select(EventAccessRules.EffectiveCapacity).FirstOrDefault();
                    if (capacity <= 0)
                        return false;

                    var hasWalkInOccurrence = group.Any(EventAccessRules.IsWalkInSchedule);
                    return !hasWalkInOccurrence;
                });
    }

    private static string ResolveState(
        bool requiresPass,
        bool reservationRequired,
        bool isAuthenticated,
        bool hasEligiblePass,
        bool isClosed,
        bool isSoldOut,
        bool hasExistingReservation)
    {
        if (isClosed)
            return EventAccessStates.Closed;

        if (hasExistingReservation)
            return EventAccessStates.AlreadyReserved;

        if (!reservationRequired)
        {
            if (!requiresPass)
                return EventAccessStates.FreeWalkIn;

            if (!isAuthenticated)
                return EventAccessStates.LoginRequired;

            return hasEligiblePass ? EventAccessStates.PassWalkIn : EventAccessStates.PassMissing;
        }

        if (isSoldOut)
            return requiresPass ? EventAccessStates.PassSoldOut : EventAccessStates.FreeSoldOut;

        if (!isAuthenticated)
            return EventAccessStates.LoginRequired;

        if (!requiresPass)
            return EventAccessStates.FreeRsvpOpen;

        return hasEligiblePass ? EventAccessStates.PassReserveOpen : EventAccessStates.PassMissing;
    }
}
