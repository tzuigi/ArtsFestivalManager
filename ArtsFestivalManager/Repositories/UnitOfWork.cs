using ArtsFestivalManager.Data;
using ArtsFestivalManager.Models;

namespace ArtsFestivalManager.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
    }

    public IRepository<FestivalEdition> FestivalEditions => new Repository<FestivalEdition>(_context);
    public IRepository<FestivalSection> FestivalSections => new Repository<FestivalSection>(_context);
    public IRepository<EventCategory> EventCategories => new Repository<EventCategory>(_context);
    public IRepository<Venue> Venues => new Repository<Venue>(_context);
    public IRepository<Stage> Stages => new Repository<Stage>(_context);
    public IRepository<Event> Events => new Repository<Event>(_context);
    public IRepository<EventSchedule> EventSchedules => new Repository<EventSchedule>(_context);
    public IRepository<Artist> Artists => new Repository<Artist>(_context);
    public IRepository<Sponsor> Sponsors => new Repository<Sponsor>(_context);
    public IRepository<TicketPass> TicketPasses => new Repository<TicketPass>(_context);
    public IRepository<Reservation> Reservations => new Repository<Reservation>(_context);
    public IRepository<EventArtist> EventArtists => new Repository<EventArtist>(_context);
    public IRepository<EventSponsor> EventSponsors => new Repository<EventSponsor>(_context);

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
        => await _context.SaveChangesAsync(cancellationToken);
}
