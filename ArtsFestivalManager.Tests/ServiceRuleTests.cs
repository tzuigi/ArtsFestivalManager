using ArtsFestivalManager.Data;
using ArtsFestivalManager.DTOs;
using ArtsFestivalManager.Models;
using ArtsFestivalManager.Repositories;
using ArtsFestivalManager.Services;
using Microsoft.EntityFrameworkCore;

namespace ArtsFestivalManager.Tests;

public class ServiceRuleTests
{
    [Fact]
    public async Task ScheduleRejectsSameStageOverlap()
    {
        using var context = CreateContext();
        var (_, _, stage, ev) = await SeedCoreAsync(context);
        context.EventSchedules.Add(new EventSchedule
        {
            EventId = ev.Id,
            StageId = stage.Id,
            StartDateTime = new DateTime(2030, 5, 21, 10, 0, 0),
            EndDateTime = new DateTime(2030, 5, 21, 11, 0, 0)
        });
        await context.SaveChangesAsync();

        var service = new EventScheduleService(new UnitOfWork(context));

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateAsync(new CreateScheduleDto(
            ev.Id,
            stage.Id,
            new DateTime(2030, 5, 21, 10, 30, 0),
            new DateTime(2030, 5, 21, 11, 30, 0),
            false,
            0,
            null,
            string.Empty)));
    }

    [Fact]
    public async Task ScheduleAllowsBackToBackIntervals()
    {
        using var context = CreateContext();
        var (_, _, stage, ev) = await SeedCoreAsync(context);
        context.EventSchedules.Add(new EventSchedule
        {
            EventId = ev.Id,
            StageId = stage.Id,
            StartDateTime = new DateTime(2030, 5, 21, 10, 0, 0),
            EndDateTime = new DateTime(2030, 5, 21, 11, 0, 0)
        });
        await context.SaveChangesAsync();

        var service = new EventScheduleService(new UnitOfWork(context));
        var created = await service.CreateAsync(new CreateScheduleDto(
            ev.Id,
            stage.Id,
            new DateTime(2030, 5, 21, 11, 0, 0),
            new DateTime(2030, 5, 21, 12, 0, 0),
            false,
            0,
            null,
            string.Empty));

        Assert.True(created.Id > 0);
    }

    [Fact]
    public async Task PaidEventRejectsReservationWithoutValidPass()
    {
        using var context = CreateContext();
        var (_, _, stage, ev) = await SeedCoreAsync(context, requiresTicket: true);
        var schedule = new EventSchedule
        {
            EventId = ev.Id,
            StageId = stage.Id,
            StartDateTime = new DateTime(2030, 5, 22, 19, 0, 0),
            EndDateTime = new DateTime(2030, 5, 22, 21, 0, 0)
        };
        context.EventSchedules.Add(schedule);
        await context.SaveChangesAsync();

        var service = new ReservationService(new UnitOfWork(context));

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateAsync(
            "user-1",
            new CreateReservationDto(schedule.Id, null, 1)));
    }

    [Fact]
    public async Task ReservationRejectsOverCapacity()
    {
        using var context = CreateContext();
        var (_, _, stage, ev) = await SeedCoreAsync(context, capacity: 1);
        var schedule = new EventSchedule
        {
            EventId = ev.Id,
            StageId = stage.Id,
            StartDateTime = new DateTime(2030, 5, 23, 12, 0, 0),
            EndDateTime = new DateTime(2030, 5, 23, 13, 0, 0)
        };
        context.EventSchedules.Add(schedule);
        context.Reservations.Add(new Reservation { UserId = "user-1", EventSchedule = schedule, Quantity = 1, Status = "Confirmed" });
        await context.SaveChangesAsync();

        var service = new ReservationService(new UnitOfWork(context));

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateAsync(
            "user-2",
            new CreateReservationDto(schedule.Id, null, 1)));
    }

    [Fact]
    public async Task ReservationUsesScheduleCapacityLimitWhenLowerThanStageCapacity()
    {
        using var context = CreateContext();
        var (_, _, stage, ev) = await SeedCoreAsync(context, capacity: 20);
        var schedule = new EventSchedule
        {
            EventId = ev.Id,
            StageId = stage.Id,
            StartDateTime = new DateTime(2030, 5, 23, 14, 0, 0),
            EndDateTime = new DateTime(2030, 5, 23, 15, 0, 0),
            CapacityLimit = 1
        };
        context.EventSchedules.Add(schedule);
        context.Reservations.Add(new Reservation { UserId = "user-1", EventSchedule = schedule, Quantity = 1, Status = "Confirmed" });
        await context.SaveChangesAsync();

        var service = new ReservationService(new UnitOfWork(context));

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateAsync(
            "user-2",
            new CreateReservationDto(schedule.Id, null, 1)));
    }


    [Fact]
    public async Task PaidEventAcceptsConfirmedPassCoveringSchedule()
    {
        using var context = CreateContext();
        var (_, _, stage, ev) = await SeedCoreAsync(context, requiresTicket: true);
        var schedule = new EventSchedule
        {
            EventId = ev.Id,
            StageId = stage.Id,
            StartDateTime = new DateTime(2030, 5, 22, 19, 0, 0),
            EndDateTime = new DateTime(2030, 5, 22, 21, 0, 0)
        };
        var pass = new TicketPass
        {
            UserId = "user-1",
            Category = "General",
            ValidFrom = new DateTime(2030, 5, 21),
            ValidUntil = new DateTime(2030, 5, 31),
            Status = "Confirmed"
        };
        context.EventSchedules.Add(schedule);
        context.TicketPasses.Add(pass);
        await context.SaveChangesAsync();

        var service = new ReservationService(new UnitOfWork(context));
        var reservation = await service.CreateAsync("user-1", new CreateReservationDto(schedule.Id, pass.Id, 1));

        Assert.Equal("Confirmed", reservation.Status);
    }

    [Fact]
    public async Task FreeEventAllowsUpToFourSeatsPerReservation()
    {
        using var context = CreateContext();
        var (_, _, stage, ev) = await SeedCoreAsync(context);
        var schedule = new EventSchedule
        {
            EventId = ev.Id,
            StageId = stage.Id,
            StartDateTime = new DateTime(2030, 5, 25, 10, 0, 0),
            EndDateTime = new DateTime(2030, 5, 25, 11, 0, 0)
        };
        context.EventSchedules.Add(schedule);
        await context.SaveChangesAsync();

        var service = new ReservationService(new UnitOfWork(context));
        var reservation = await service.CreateAsync("user-1", new CreateReservationDto(schedule.Id, null, 4));

        Assert.Equal(4, reservation.Quantity);
    }

    [Fact]
    public async Task FreeWalkInScheduleRejectsReservation()
    {
        using var context = CreateContext();
        var (_, _, stage, ev) = await SeedCoreAsync(context);
        var schedule = new EventSchedule
        {
            EventId = ev.Id,
            StageId = stage.Id,
            StartDateTime = new DateTime(2030, 5, 26, 10, 0, 0),
            EndDateTime = new DateTime(2030, 5, 26, 11, 0, 0),
            Notes = "Acces liber"
        };
        context.EventSchedules.Add(schedule);
        await context.SaveChangesAsync();

        var service = new ReservationService(new UnitOfWork(context));

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateAsync(
            "user-1",
            new CreateReservationDto(schedule.Id, null, 1)));
    }

    [Fact]
    public async Task PassEventRejectsQuantityGreaterThanOne()
    {
        using var context = CreateContext();
        var (_, _, stage, ev) = await SeedCoreAsync(context, requiresTicket: true);
        var schedule = new EventSchedule
        {
            EventId = ev.Id,
            StageId = stage.Id,
            StartDateTime = new DateTime(2030, 5, 27, 19, 0, 0),
            EndDateTime = new DateTime(2030, 5, 27, 21, 0, 0)
        };
        var pass = new TicketPass
        {
            UserId = "user-1",
            Category = "General",
            ValidFrom = new DateTime(2030, 5, 21),
            ValidUntil = new DateTime(2030, 5, 31),
            Status = "Confirmed"
        };
        context.EventSchedules.Add(schedule);
        context.TicketPasses.Add(pass);
        await context.SaveChangesAsync();

        var service = new ReservationService(new UnitOfWork(context));

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateAsync(
            "user-1",
            new CreateReservationDto(schedule.Id, pass.Id, 2)));
    }

    [Fact]
    public async Task GeneralPassBlocksAdditionalPassPurchase()
    {
        using var context = CreateContext();
        context.TicketPasses.Add(new TicketPass
        {
            UserId = "user-1",
            Category = "General",
            ValidFrom = new DateTime(2030, 5, 21),
            ValidUntil = new DateTime(2030, 5, 31),
            Status = "Confirmed"
        });
        await context.SaveChangesAsync();

        var service = new TicketPassService(new UnitOfWork(context), new AlwaysApprovedPayment());

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.PurchaseAsync(
            "user-1",
            new PurchasePassDto(
                "Day",
                new DateTime(2030, 5, 22),
                new DateTime(2030, 5, 22, 23, 59, 0),
                45,
                "4111111111111111",
                "12/30",
                "123")));
    }

    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    private static async Task<(FestivalEdition Edition, FestivalSection Section, Stage Stage, Event Event)> SeedCoreAsync(
        AppDbContext context,
        bool requiresTicket = false,
        int capacity = 20)
    {
        var edition = new FestivalEdition { Name = "Test Edition", Year = Random.Shared.Next(1000, 9999), StartDate = new DateTime(2030, 5, 21), EndDate = new DateTime(2030, 5, 31) };
        var section = new FestivalSection { NameRo = "Teatru", NameEn = "Theatre", FestivalEdition = edition };
        var category = new EventCategory { NameRo = "Piesa de teatru", NameEn = "Theatre play" };
        var venue = new Venue { Name = Guid.NewGuid().ToString(), Address = "Address", City = "Craiova", TotalCapacity = capacity };
        var stage = new Stage { Name = "Stage", Venue = venue, Capacity = capacity };
        var ev = new Event
        {
            Title = "Test Event",
            Description = "Test",
            FestivalEdition = edition,
            FestivalSection = section,
            EventCategory = category,
            RequiresTicket = requiresTicket,
            IsPublished = true
        };

        context.AddRange(edition, section, category, venue, stage, ev);
        await context.SaveChangesAsync();
        return (edition, section, stage, ev);
    }

    private sealed class AlwaysApprovedPayment : IPaymentMockService
    {
        public Task<bool> ProcessPaymentAsync(string cardNumber, string cardExpiration, string cvv, decimal amount, CancellationToken cancellationToken = default)
            => Task.FromResult(true);
    }
}
