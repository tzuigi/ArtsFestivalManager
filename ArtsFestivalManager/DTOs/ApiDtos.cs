using System.ComponentModel.DataAnnotations;

namespace ArtsFestivalManager.DTOs;

public record LoginDto([Required, EmailAddress] string Email, [Required] string Password);
public record RegisterDto([Required] string FullName, [Required, EmailAddress] string Email, [Required, MinLength(6)] string Password);
public record AuthResponseDto(string Token, int ExpiresIn);

public record LookupDto(int Id, string NameRo, string NameEn);

public record EventSummaryDto(
    int Id,
    string Title,
    string AgeRating,
    string CategoryNameRo,
    string CategoryNameEn,
    string SectionNameRo,
    string SectionNameEn,
    bool RequiresTicket,
    bool IsPublished,
    string ImageUrl,
    List<EventScheduleDto> Schedules);

public record AdminDashboardDto(
    AdminStatsDto Stats,
    List<AdminEventRowDto> Events);

public record AdminStatsDto(
    int Events,
    int Artists,
    int Sponsors,
    int Venues);

public record AdminEventRowDto(
    int Id,
    string Title,
    string CategoryNameRo,
    string CategoryNameEn,
    string SectionNameRo,
    string SectionNameEn,
    bool RequiresTicket,
    int ScheduleCount,
    int ReservedQuantity,
    int Capacity,
    DateTime? NextStartDateTime,
    string NextVenueName);

public record AdminEventDetailDto(
    int Id,
    string Title,
    string Description,
    int FestivalEditionId,
    int FestivalSectionId,
    int EventCategoryId,
    string Country,
    string Language,
    int DurationMinutes,
    string AgeRating,
    bool RequiresTicket,
    string ImageUrl,
    List<int> ArtistIds,
    List<EventScheduleDto> Schedules);

public record EventDetailDto(
    int Id,
    string Title,
    string Description,
    string CategoryNameRo,
    string CategoryNameEn,
    string SectionNameRo,
    string SectionNameEn,
    string Country,
    string Language,
    int DurationMinutes,
    string AgeRating,
    bool RequiresTicket,
    string ImageUrl,
    bool IsPublished,
    List<string> Artists,
    List<EventScheduleDto> Schedules);

public record EventScheduleDto(
    int Id,
    int EventId,
    string EventTitle,
    int StageId,
    string StageName,
    string VenueName,
    DateTime StartDateTime,
    DateTime EndDateTime,
    bool IsAllDay,
    decimal Price,
    int? CapacityLimit,
    int Capacity,
    int ReservedQuantity);

public record CreateEventDto(
    [Required, MaxLength(180)] string Title,
    [Required] string Description,
    [Range(1, int.MaxValue)] int FestivalEditionId,
    [Range(1, int.MaxValue)] int FestivalSectionId,
    [Range(1, int.MaxValue)] int EventCategoryId,
    [Required] string Country,
    [Required] string Language,
    [Range(1, 1440)] int DurationMinutes,
    [Required] string AgeRating,
    bool RequiresTicket,
    string ImageUrl,
    List<int> ArtistIds,
    List<CreateArtistDto> NewArtists,
    UpsertScheduleDto? Schedule);

public record UpdateEventDto(
    [Required, MaxLength(180)] string Title,
    [Required] string Description,
    [Range(1, int.MaxValue)] int FestivalEditionId,
    [Range(1, int.MaxValue)] int FestivalSectionId,
    [Range(1, int.MaxValue)] int EventCategoryId,
    [Required] string Country,
    [Required] string Language,
    [Range(1, 1440)] int DurationMinutes,
    [Required] string AgeRating,
    bool RequiresTicket,
    string ImageUrl,
    List<int> ArtistIds,
    List<CreateArtistDto> NewArtists,
    UpsertScheduleDto? Schedule);

public record UpsertScheduleDto(
    int? Id,
    [Range(1, int.MaxValue)] int StageId,
    DateTime StartDateTime,
    DateTime EndDateTime,
    bool IsAllDay,
    [Range(0, 100000)] decimal Price,
    [Range(1, int.MaxValue)] int? CapacityLimit,
    string Notes);

public record CreateScheduleDto(
    [Range(1, int.MaxValue)] int EventId,
    [Range(1, int.MaxValue)] int StageId,
    DateTime StartDateTime,
    DateTime EndDateTime,
    bool IsAllDay,
    [Range(0, 100000)] decimal Price,
    [Range(1, int.MaxValue)] int? CapacityLimit,
    string Notes);

public record UpdateScheduleDto(
    [Range(1, int.MaxValue)] int StageId,
    DateTime StartDateTime,
    DateTime EndDateTime,
    bool IsAllDay,
    [Range(0, 100000)] decimal Price,
    [Range(1, int.MaxValue)] int? CapacityLimit,
    string Notes);

public record VenueDto(int Id, string Name, string Address, string City, int TotalCapacity, List<StageDto> Stages);
public record StageDto(int Id, string Name, int VenueId, string VenueName, int Capacity);
public record CreateVenueDto([Required] string Name, [Required] string Address, [Required] string City, [Range(1, int.MaxValue)] int TotalCapacity);
public record CreateStageDto([Required] string Name, [Range(1, int.MaxValue)] int VenueId, [Range(1, int.MaxValue)] int Capacity);

public record ArtistDto(int Id, string Name, string Profession, string CountryCode, string Bio);
public record CreateArtistDto([Required] string Name, [Required] string Profession, [Required, StringLength(2, MinimumLength = 2)] string CountryCode, string Bio);

public record SponsorDto(int Id, string Name, string Category, string LogoUrl, string WebsiteUrl);
public record CreateSponsorDto(
    [Required] string Name,
    [Required] string Category,
    [Required] string ContactName,
    [Required, EmailAddress] string ContactEmail,
    [Required] string LogoUrl,
    [Required] string WebsiteUrl);

public record PurchasePassDto(
    [Required] string Category,
    DateTime ValidFrom,
    DateTime ValidUntil,
    [Range(0, 100000)] decimal Price,
    [Required] string CardNumber,
    [Required] string CardExpiration,
    [Required] string Cvv);
public record TicketPassDto(int Id, string Category, DateTime ValidFrom, DateTime ValidUntil, decimal Price, string Status, DateTime PurchasedAt);

public record CreateReservationDto([Range(1, int.MaxValue)] int EventScheduleId, int? TicketPassId, [Range(1, 4)] int Quantity);
public record ReservationDto(int Id, int EventScheduleId, string EventTitle, string StageName, string VenueName, DateTime StartDateTime, int Quantity, string Status, DateTime ReservedAt);

public record EventAccessDto(
    int EventId,
    bool IsAuthenticated,
    bool RequiresPass,
    List<ScheduleAccessDto> Schedules);

public record ScheduleAccessDto(
    int EventScheduleId,
    string State,
    bool ReservationRequired,
    bool IsSoldOut,
    bool IsClosed,
    int Capacity,
    int ReservedQuantity,
    int RemainingQuantity,
    int MaxQuantityPerUser,
    int? ExistingReservationId,
    int ExistingReservationQuantity,
    List<int> EligiblePassIds);
