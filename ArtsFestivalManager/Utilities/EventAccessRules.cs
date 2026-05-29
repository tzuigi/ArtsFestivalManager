using System.Globalization;
using System.Text;
using ArtsFestivalManager.Models;

namespace ArtsFestivalManager.Utilities;

public static class EventAccessRules
{
    private static readonly string[] WalkInKeywords =
    {
        "acces liber",
        "free entry",
        "just turn up",
        "fara rezervare",
        "fără rezervare",
        "no reservation"
    };

    public static bool IsWalkInSchedule(EventSchedule schedule)
        => HasWalkInHint(schedule.Notes);

    public static bool IsReservationRequired(EventSchedule schedule)
    {
        var capacity = EffectiveCapacity(schedule);
        if (capacity <= 0)
            return false;

        return !IsWalkInSchedule(schedule);
    }

    public static int MaxQuantityPerUser(Event ev)
        => ev.RequiresTicket ? 1 : 4;

    public static bool IsClosed(EventSchedule schedule, DateTime nowUtc)
        => schedule.EndDateTime <= nowUtc;

    public static bool IsSoldOut(EventSchedule schedule, int reservedQuantity)
    {
        if (!IsReservationRequired(schedule))
            return false;

        var capacity = EffectiveCapacity(schedule);
        return capacity > 0 && reservedQuantity >= capacity;
    }

    public static int RemainingCapacity(EventSchedule schedule, int reservedQuantity)
    {
        if (!IsReservationRequired(schedule))
            return int.MaxValue;

        var capacity = EffectiveCapacity(schedule);
        if (capacity <= 0)
            return 0;

        return Math.Max(0, capacity - reservedQuantity);
    }

    public static bool PassCoversSchedule(TicketPass pass, string userId, EventSchedule schedule)
    {
        if (pass.UserId != userId || pass.Status != "Confirmed")
            return false;

        return pass.ValidFrom <= schedule.StartDateTime && pass.ValidUntil >= schedule.EndDateTime;
    }

    public static int EffectiveCapacity(EventSchedule schedule)
        => schedule.CapacityLimit ?? schedule.Stage?.Capacity ?? 0;

    private static bool HasWalkInHint(string? notes)
    {
        if (string.IsNullOrWhiteSpace(notes))
            return false;

        var normalized = notes
            .Normalize(NormalizationForm.FormD)
            .Where(ch => CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
            .Aggregate(new StringBuilder(), (builder, ch) => builder.Append(char.ToLowerInvariant(ch)))
            .ToString();

        return WalkInKeywords.Any(normalized.Contains);
    }
}
