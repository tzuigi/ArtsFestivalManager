using ArtsFestivalManager.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ArtsFestivalManager.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<StaffProfile> StaffProfiles => Set<StaffProfile>();
    public DbSet<FestivalEdition> FestivalEditions => Set<FestivalEdition>();
    public DbSet<FestivalSection> FestivalSections => Set<FestivalSection>();
    public DbSet<EventCategory> EventCategories => Set<EventCategory>();
    public DbSet<Venue> Venues => Set<Venue>();
    public DbSet<Stage> Stages => Set<Stage>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<EventSchedule> EventSchedules => Set<EventSchedule>();
    public DbSet<Artist> Artists => Set<Artist>();
    public DbSet<Sponsor> Sponsors => Set<Sponsor>();
    public DbSet<TicketPass> TicketPasses => Set<TicketPass>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<EventArtist> EventArtists => Set<EventArtist>();
    public DbSet<EventSponsor> EventSponsors => Set<EventSponsor>();
    public DbSet<StaffVenueAssignment> StaffVenueAssignments => Set<StaffVenueAssignment>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>()
            .HasOne(u => u.StaffProfile)
            .WithOne(p => p.User)
            .HasForeignKey<StaffProfile>(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<FestivalEdition>()
            .HasIndex(e => e.Year)
            .IsUnique();

        builder.Entity<Venue>()
            .HasIndex(v => new { v.Name, v.Address })
            .IsUnique();

        builder.Entity<Stage>()
            .HasIndex(s => new { s.VenueId, s.Name })
            .IsUnique();

        builder.Entity<Artist>()
            .HasIndex(a => new { a.Name, a.Profession, a.CountryCode })
            .IsUnique();

        builder.Entity<Sponsor>()
            .HasIndex(s => s.Name)
            .IsUnique();

        builder.Entity<EventArtist>()
            .HasIndex(ea => new { ea.EventId, ea.ArtistId })
            .IsUnique();

        builder.Entity<EventSponsor>()
            .HasIndex(es => new { es.EventId, es.SponsorId })
            .IsUnique();

        builder.Entity<StaffVenueAssignment>()
            .HasIndex(sva => new { sva.StaffProfileId, sva.VenueId, sva.ShiftStart })
            .IsUnique();

        builder.Entity<EventSchedule>()
            .Property(s => s.Price)
            .HasPrecision(18, 2);

        builder.Entity<TicketPass>()
            .Property(p => p.Price)
            .HasPrecision(18, 2);

        builder.Entity<EventSchedule>()
            .ToTable(t => t.HasCheckConstraint("ck_event_schedule_interval", "\"EndDateTime\" > \"StartDateTime\""));

        builder.Entity<TicketPass>()
            .ToTable(t => t.HasCheckConstraint("ck_ticket_pass_interval", "\"ValidUntil\" >= \"ValidFrom\""));

        builder.Entity<Reservation>()
            .ToTable(t => t.HasCheckConstraint("ck_reservation_quantity", "\"Quantity\" > 0"));
    }
}
