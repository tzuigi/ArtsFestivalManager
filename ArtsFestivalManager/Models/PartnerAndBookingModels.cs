using System.ComponentModel.DataAnnotations;

namespace ArtsFestivalManager.Models;

public class Artist : BaseEntity
{
    [MaxLength(140)]
    public string Name { get; set; } = string.Empty;
    [MaxLength(80)]
    public string Profession { get; set; } = string.Empty;
    [MaxLength(2)]
    public string CountryCode { get; set; } = string.Empty;
    [MaxLength(1200)]
    public string Bio { get; set; } = string.Empty;
    public virtual ICollection<EventArtist> EventArtists { get; set; } = new List<EventArtist>();
}

public class Sponsor : BaseEntity
{
    [MaxLength(140)]
    public string Name { get; set; } = string.Empty;
    [MaxLength(80)]
    public string Category { get; set; } = string.Empty;
    [MaxLength(120)]
    public string ContactName { get; set; } = string.Empty;
    [MaxLength(254)]
    public string ContactEmail { get; set; } = string.Empty;
    [MaxLength(600)]
    public string LogoUrl { get; set; } = string.Empty;
    [MaxLength(600)]
    public string WebsiteUrl { get; set; } = string.Empty;
    public virtual ICollection<EventSponsor> EventSponsors { get; set; } = new List<EventSponsor>();
}

public class TicketPass : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public virtual ApplicationUser? User { get; set; }
    [MaxLength(60)]
    public string Category { get; set; } = string.Empty;
    public DateTime ValidFrom { get; set; }
    public DateTime ValidUntil { get; set; }
    public decimal Price { get; set; }
    [MaxLength(30)]
    public string Status { get; set; } = "Confirmed";
    public DateTime PurchasedAt { get; set; } = DateTime.UtcNow;
    public virtual ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}

public class Reservation : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public virtual ApplicationUser? User { get; set; }
    public int EventScheduleId { get; set; }
    public virtual EventSchedule? EventSchedule { get; set; }
    public int? TicketPassId { get; set; }
    public virtual TicketPass? TicketPass { get; set; }
    public int Quantity { get; set; } = 1;
    [MaxLength(30)]
    public string Status { get; set; } = "Confirmed";
    public DateTime ReservedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CancelledAt { get; set; }
}

public class EventArtist : BaseEntity
{
    public int EventId { get; set; }
    public virtual Event? Event { get; set; }
    public int ArtistId { get; set; }
    public virtual Artist? Artist { get; set; }
    [MaxLength(80)]
    public string Role { get; set; } = string.Empty;
}

public class EventSponsor : BaseEntity
{
    public int EventId { get; set; }
    public virtual Event? Event { get; set; }
    public int SponsorId { get; set; }
    public virtual Sponsor? Sponsor { get; set; }
    [MaxLength(80)]
    public string SponsorshipType { get; set; } = string.Empty;
}

public class StaffVenueAssignment : BaseEntity
{
    public int StaffProfileId { get; set; }
    public virtual StaffProfile? StaffProfile { get; set; }
    public int VenueId { get; set; }
    public virtual Venue? Venue { get; set; }
    public DateTime ShiftStart { get; set; }
    public DateTime ShiftEnd { get; set; }
}
