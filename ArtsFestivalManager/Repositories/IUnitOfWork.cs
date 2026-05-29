using ArtsFestivalManager.Models;

namespace ArtsFestivalManager.Repositories;

public interface IUnitOfWork
{
    IRepository<FestivalEdition> FestivalEditions { get; }
    IRepository<FestivalSection> FestivalSections { get; }
    IRepository<EventCategory> EventCategories { get; }
    IRepository<Venue> Venues { get; }
    IRepository<Stage> Stages { get; }
    IRepository<Event> Events { get; }
    IRepository<EventSchedule> EventSchedules { get; }
    IRepository<Artist> Artists { get; }
    IRepository<Sponsor> Sponsors { get; }
    IRepository<TicketPass> TicketPasses { get; }
    IRepository<Reservation> Reservations { get; }
    IRepository<EventArtist> EventArtists { get; }
    IRepository<EventSponsor> EventSponsors { get; }
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
