using ArtsFestivalManager.DTOs;
using ArtsFestivalManager.Mappings;
using ArtsFestivalManager.Models;
using ArtsFestivalManager.Repositories;
using ArtsFestivalManager.Utilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace ArtsFestivalManager.Services;

public interface IAdminEventService
{
    Task<AdminDashboardDto> GetDashboardAsync(CancellationToken cancellationToken = default);
    Task<AdminEventDetailDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Event> CreateAsync(CreateEventDto dto, CancellationToken cancellationToken = default);
    Task<Event> UpdateAsync(int id, UpdateEventDto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}

public class AdminEventService : IAdminEventService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEventScheduleService _eventScheduleService;
    private readonly ILogger<AdminEventService> _logger;

    public AdminEventService(
        IUnitOfWork unitOfWork,
        IEventScheduleService eventScheduleService,
        ILogger<AdminEventService>? logger = null)
    {
        _unitOfWork = unitOfWork;
        _eventScheduleService = eventScheduleService;
        _logger = logger ?? NullLogger<AdminEventService>.Instance;
    }

    public async Task<AdminDashboardDto> GetDashboardAsync(CancellationToken cancellationToken = default)
    {
        var events = await AdminEventsQuery()
            .OrderBy(e => e.Schedules.Min(s => (DateTime?)s.StartDateTime) ?? DateTime.MaxValue)
            .ThenBy(e => e.Title)
            .ToListAsync(cancellationToken);

        var stats = new AdminStatsDto(
            events.Count,
            await _unitOfWork.Artists.Query().CountAsync(cancellationToken),
            await _unitOfWork.Sponsors.Query().CountAsync(cancellationToken),
            await _unitOfWork.Venues.Query().CountAsync(cancellationToken));

        return new AdminDashboardDto(stats, events.Select(ToAdminRow).ToList());
    }

    public async Task<AdminEventDetailDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var item = await AdminEventsQuery().FirstOrDefaultAsync(e => e.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException("Evenimentul nu a fost gasit.");

        return ToAdminDetail(item);
    }

    public async Task<Event> CreateAsync(CreateEventDto dto, CancellationToken cancellationToken = default)
    {
        var item = new Event();
        Apply(item, dto);

        await _unitOfWork.Events.AddAsync(item, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        var artistIds = await ResolveArtistIdsAsync(dto.ArtistIds, dto.NewArtists, cancellationToken);
        await ReplaceArtistLinksAsync(item.Id, artistIds, cancellationToken);
        await UpsertScheduleAsync(item.Id, dto.Schedule, cancellationToken);

        _logger.LogInformation("Created admin event {EventId} ({Title})", item.Id, item.Title);
        return item;
    }

    public async Task<Event> UpdateAsync(int id, UpdateEventDto dto, CancellationToken cancellationToken = default)
    {
        var item = await _unitOfWork.Events.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException("Evenimentul nu a fost gasit.");

        Apply(item, dto);
        _unitOfWork.Events.Update(item);
        var artistIds = await ResolveArtistIdsAsync(dto.ArtistIds, dto.NewArtists, cancellationToken);
        await ReplaceArtistLinksAsync(id, artistIds, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await UpsertScheduleAsync(id, dto.Schedule, cancellationToken);

        _logger.LogInformation("Updated admin event {EventId} ({Title})", item.Id, item.Title);
        return item;
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var item = await _unitOfWork.Events.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException("Evenimentul nu a fost gasit.");

        _unitOfWork.Events.Delete(item);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Deleted admin event {EventId}", id);
    }

    private IQueryable<Event> AdminEventsQuery() => _unitOfWork.Events.Query()
        .Include(e => e.EventCategory)
        .Include(e => e.FestivalSection)
        .Include(e => e.Schedules)
            .ThenInclude(s => s.Stage)
                .ThenInclude(s => s!.Venue)
        .Include(e => e.Schedules)
            .ThenInclude(s => s.Reservations)
        .Include(e => e.EventArtists)
            .ThenInclude(ea => ea.Artist);

    private static void Apply(Event item, CreateEventDto dto)
    {
        item.Title = dto.Title.Trim();
        item.Description = dto.Description.Trim();
        item.FestivalEditionId = dto.FestivalEditionId;
        item.FestivalSectionId = dto.FestivalSectionId;
        item.EventCategoryId = dto.EventCategoryId;
        item.Country = dto.Country.Trim();
        item.Language = dto.Language.Trim();
        item.DurationMinutes = dto.DurationMinutes;
        item.AgeRating = dto.AgeRating.Trim();
        item.RequiresTicket = dto.RequiresTicket;
        item.ImageUrl = dto.ImageUrl.Trim();
        item.IsPublished = true;
    }

    private static void Apply(Event item, UpdateEventDto dto)
    {
        item.Title = dto.Title.Trim();
        item.Description = dto.Description.Trim();
        item.FestivalEditionId = dto.FestivalEditionId;
        item.FestivalSectionId = dto.FestivalSectionId;
        item.EventCategoryId = dto.EventCategoryId;
        item.Country = dto.Country.Trim();
        item.Language = dto.Language.Trim();
        item.DurationMinutes = dto.DurationMinutes;
        item.AgeRating = dto.AgeRating.Trim();
        item.RequiresTicket = dto.RequiresTicket;
        item.ImageUrl = dto.ImageUrl.Trim();
        item.IsPublished = true;
    }

    private async Task ReplaceArtistLinksAsync(int eventId, IEnumerable<int> artistIds, CancellationToken cancellationToken)
    {
        var existingArtists = await _unitOfWork.EventArtists.Query()
            .Where(ea => ea.EventId == eventId)
            .ToListAsync(cancellationToken);

        foreach (var link in existingArtists)
            _unitOfWork.EventArtists.Delete(link);

        var existingSponsors = await _unitOfWork.EventSponsors.Query()
            .Where(es => es.EventId == eventId)
            .ToListAsync(cancellationToken);

        foreach (var link in existingSponsors)
            _unitOfWork.EventSponsors.Delete(link);

        foreach (var artistId in artistIds.Distinct())
            await _unitOfWork.EventArtists.AddAsync(new EventArtist { EventId = eventId, ArtistId = artistId }, cancellationToken);
    }

    private async Task<List<int>> ResolveArtistIdsAsync(
        IEnumerable<int> existingArtistIds,
        IEnumerable<CreateArtistDto> newArtists,
        CancellationToken cancellationToken)
    {
        var artistIds = existingArtistIds.Where(id => id > 0).Distinct().ToList();

        foreach (var dto in newArtists.Where(a => !string.IsNullOrWhiteSpace(a.Name)))
        {
            var name = dto.Name.Trim();
            var profession = dto.Profession.Trim();
            var countryCode = dto.CountryCode.Trim().ToUpperInvariant();
            var bio = dto.Bio.Trim();

            var existing = await _unitOfWork.Artists.Query()
                .FirstOrDefaultAsync(a =>
                    a.Name == name &&
                    a.Profession == profession &&
                    a.CountryCode == countryCode,
                    cancellationToken);

            if (existing != null)
            {
                artistIds.Add(existing.Id);
                continue;
            }

            var artist = new Artist
            {
                Name = name,
                Profession = profession,
                CountryCode = countryCode,
                Bio = bio
            };

            await _unitOfWork.Artists.AddAsync(artist, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            artistIds.Add(artist.Id);
        }

        return artistIds.Distinct().ToList();
    }

    private async Task UpsertScheduleAsync(int eventId, UpsertScheduleDto? dto, CancellationToken cancellationToken)
    {
        if (dto == null || dto.StageId <= 0)
            return;

        if (dto.Id.HasValue)
        {
            var existing = await _unitOfWork.EventSchedules.Query()
                .FirstOrDefaultAsync(s => s.Id == dto.Id.Value && s.EventId == eventId, cancellationToken)
                ?? throw new KeyNotFoundException("Programarea nu a fost gasita.");

            await _eventScheduleService.UpdateAsync(existing.Id, new UpdateScheduleDto(
                dto.StageId,
                dto.StartDateTime,
                dto.EndDateTime,
                dto.IsAllDay,
                dto.Price,
                dto.CapacityLimit,
                dto.Notes), cancellationToken);
            return;
        }

        await _eventScheduleService.CreateAsync(new CreateScheduleDto(
            eventId,
            dto.StageId,
            dto.StartDateTime,
            dto.EndDateTime,
            dto.IsAllDay,
            dto.Price,
            dto.CapacityLimit,
            dto.Notes), cancellationToken);
    }

    private static AdminEventRowDto ToAdminRow(Event item)
    {
        var nextSchedule = item.Schedules
            .Where(s => s.StartDateTime >= DateTime.UtcNow)
            .OrderBy(s => s.StartDateTime)
            .FirstOrDefault()
            ?? item.Schedules.OrderByDescending(s => s.StartDateTime).FirstOrDefault();

        return new AdminEventRowDto(
            item.Id,
            item.Title,
            item.EventCategory?.NameRo ?? string.Empty,
            item.EventCategory?.NameEn ?? string.Empty,
            item.FestivalSection?.NameRo ?? string.Empty,
            item.FestivalSection?.NameEn ?? string.Empty,
            item.RequiresTicket,
            item.Schedules.Count,
            item.Schedules.Sum(s => s.Reservations.Where(r => r.Status == "Confirmed").Sum(r => r.Quantity)),
            item.Schedules.Sum(EventAccessRules.EffectiveCapacity),
            nextSchedule?.StartDateTime,
            nextSchedule?.Stage?.Venue?.Name ?? string.Empty);
    }

    private static AdminEventDetailDto ToAdminDetail(Event item) => new(
        item.Id,
        item.Title,
        item.Description,
        item.FestivalEditionId,
        item.FestivalSectionId,
        item.EventCategoryId,
        item.Country,
        item.Language,
        item.DurationMinutes,
        item.AgeRating,
        item.RequiresTicket,
        item.ImageUrl,
        item.EventArtists.Select(ea => ea.ArtistId).ToList(),
        item.Schedules.OrderBy(s => s.StartDateTime).Select(s => s.ToDto()).ToList());
}
