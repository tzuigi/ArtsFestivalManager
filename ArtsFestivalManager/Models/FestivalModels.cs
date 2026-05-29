using System.ComponentModel.DataAnnotations;

namespace ArtsFestivalManager.Models;

public class StaffProfile : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public virtual ApplicationUser? User { get; set; }
    public string Department { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Function { get; set; } = string.Empty;
    public virtual ICollection<StaffVenueAssignment> VenueAssignments { get; set; } = new List<StaffVenueAssignment>();
}

public class FestivalEdition : BaseEntity
{
    [MaxLength(120)]
    public string Name { get; set; } = string.Empty;
    public int Year { get; set; }
    [MaxLength(160)]
    public string Theme { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public virtual ICollection<FestivalSection> Sections { get; set; } = new List<FestivalSection>();
    public virtual ICollection<Event> Events { get; set; } = new List<Event>();
}

public class FestivalSection : BaseEntity
{
    [MaxLength(120)]
    public string NameRo { get; set; } = string.Empty;
    [MaxLength(120)]
    public string NameEn { get; set; } = string.Empty;
    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;
    public int FestivalEditionId { get; set; }
    public virtual FestivalEdition? FestivalEdition { get; set; }
    public virtual ICollection<Event> Events { get; set; } = new List<Event>();
}

public class EventCategory : BaseEntity
{
    [MaxLength(80)]
    public string NameRo { get; set; } = string.Empty;
    [MaxLength(80)]
    public string NameEn { get; set; } = string.Empty;
    public virtual ICollection<Event> Events { get; set; } = new List<Event>();
}

public class Venue : BaseEntity
{
    [MaxLength(140)]
    public string Name { get; set; } = string.Empty;
    [MaxLength(250)]
    public string Address { get; set; } = string.Empty;
    [MaxLength(80)]
    public string City { get; set; } = string.Empty;
    public int TotalCapacity { get; set; }
    public virtual ICollection<Stage> Stages { get; set; } = new List<Stage>();
}

public class Stage : BaseEntity
{
    [MaxLength(120)]
    public string Name { get; set; } = string.Empty;
    public int VenueId { get; set; }
    public virtual Venue? Venue { get; set; }
    public int Capacity { get; set; }
    public virtual ICollection<EventSchedule> Schedules { get; set; } = new List<EventSchedule>();
}

public class Event : BaseEntity
{
    [MaxLength(180)]
    public string Title { get; set; } = string.Empty;
    [MaxLength(4000)]
    public string Description { get; set; } = string.Empty;
    public int FestivalEditionId { get; set; }
    public virtual FestivalEdition? FestivalEdition { get; set; }
    public int FestivalSectionId { get; set; }
    public virtual FestivalSection? FestivalSection { get; set; }
    public int EventCategoryId { get; set; }
    public virtual EventCategory? EventCategory { get; set; }
    [MaxLength(80)]
    public string Country { get; set; } = string.Empty;
    [MaxLength(80)]
    public string Language { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    [MaxLength(40)]
    public string AgeRating { get; set; } = string.Empty;
    public bool RequiresTicket { get; set; }
    [MaxLength(600)]
    public string ImageUrl { get; set; } = string.Empty;
    public bool IsPublished { get; set; } = true;
    public virtual ICollection<EventSchedule> Schedules { get; set; } = new List<EventSchedule>();
    public virtual ICollection<EventArtist> EventArtists { get; set; } = new List<EventArtist>();
    public virtual ICollection<EventSponsor> EventSponsors { get; set; } = new List<EventSponsor>();
}

public class EventSchedule : BaseEntity
{
    public int EventId { get; set; }
    public virtual Event? Event { get; set; }
    public int StageId { get; set; }
    public virtual Stage? Stage { get; set; }
    public DateTime StartDateTime { get; set; }
    public DateTime EndDateTime { get; set; }
    public bool IsAllDay { get; set; }
    public decimal Price { get; set; }
    public int? CapacityLimit { get; set; }
    [MaxLength(500)]
    public string Notes { get; set; } = string.Empty;
    public virtual ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
