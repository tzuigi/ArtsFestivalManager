using ArtsFestivalManager.DTOs;
using ArtsFestivalManager.Models;
using ArtsFestivalManager.Utilities;

namespace ArtsFestivalManager.Mappings;

public static class DtoMappings
{
    public static EventSummaryDto ToSummaryDto(this Event e) => new(
        e.Id,
        e.Title,
        e.AgeRating,
        e.EventCategory?.NameRo ?? string.Empty,
        e.EventCategory?.NameEn ?? string.Empty,
        e.FestivalSection?.NameRo ?? string.Empty,
        e.FestivalSection?.NameEn ?? string.Empty,
        e.RequiresTicket,
        e.IsPublished,
        e.ImageUrl,
        e.Schedules.OrderBy(s => s.StartDateTime).Select(s => s.ToDto()).ToList());

    public static EventDetailDto ToDetailDto(this Event e) => new(
        e.Id,
        e.Title,
        e.Description,
        e.EventCategory?.NameRo ?? string.Empty,
        e.EventCategory?.NameEn ?? string.Empty,
        e.FestivalSection?.NameRo ?? string.Empty,
        e.FestivalSection?.NameEn ?? string.Empty,
        e.Country,
        e.Language,
        e.DurationMinutes,
        e.AgeRating,
        e.RequiresTicket,
        e.ImageUrl,
        e.IsPublished,
        e.EventArtists
            .Select(ea => ea.Artist == null ? string.Empty : $"{ea.Artist.Name} ({ea.Artist.CountryCode})")
            .Where(n => n.Length > 0)
            .ToList(),
        e.Schedules.OrderBy(s => s.StartDateTime).Select(s => s.ToDto()).ToList());

    public static EventScheduleDto ToDto(this EventSchedule s) => new(
        s.Id,
        s.EventId,
        s.Event?.Title ?? string.Empty,
        s.StageId,
        s.Stage?.Name ?? string.Empty,
        s.Stage?.Venue?.Name ?? string.Empty,
        s.StartDateTime,
        s.EndDateTime,
        s.IsAllDay,
        s.Price,
        s.CapacityLimit,
        EventAccessRules.EffectiveCapacity(s),
        s.Reservations.Where(r => r.Status == "Confirmed").Sum(r => r.Quantity));

    public static VenueDto ToDto(this Venue v) => new(
        v.Id,
        v.Name,
        v.Address,
        v.City,
        v.TotalCapacity,
        v.Stages.Select(s => s.ToDto()).ToList());

    public static StageDto ToDto(this Stage s) => new(s.Id, s.Name, s.VenueId, s.Venue?.Name ?? string.Empty, s.Capacity);
    public static ArtistDto ToDto(this Artist a) => new(a.Id, a.Name, a.Profession, a.CountryCode, a.Bio);
    public static SponsorDto ToDto(this Sponsor s) => new(s.Id, s.Name, s.Category, s.LogoUrl, s.WebsiteUrl);
    public static TicketPassDto ToDto(this TicketPass p) => new(p.Id, p.Category, p.ValidFrom, p.ValidUntil, p.Price, p.Status, p.PurchasedAt);

    public static ReservationDto ToDto(this Reservation r) => new(
        r.Id,
        r.EventScheduleId,
        r.EventSchedule?.Event?.Title ?? string.Empty,
        r.EventSchedule?.Stage?.Name ?? string.Empty,
        r.EventSchedule?.Stage?.Venue?.Name ?? string.Empty,
        r.EventSchedule?.StartDateTime ?? default,
        r.Quantity,
        r.Status,
        r.ReservedAt);
}
