using ArtsFestivalManager.DTOs;
using ArtsFestivalManager.Models;
using ArtsFestivalManager.Repositories;
using ArtsFestivalManager.Utilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace ArtsFestivalManager.Services;

public interface ITicketPassService
{
    Task<TicketPass> PurchaseAsync(string userId, PurchasePassDto dto, CancellationToken cancellationToken = default);
}

public class TicketPassService : ITicketPassService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPaymentMockService _payment;
    private readonly ILogger<TicketPassService> _logger;

    public TicketPassService(IUnitOfWork unitOfWork, IPaymentMockService payment, ILogger<TicketPassService>? logger = null)
    {
        _unitOfWork = unitOfWork;
        _payment = payment;
        _logger = logger ?? NullLogger<TicketPassService>.Instance;
    }

    public async Task<TicketPass> PurchaseAsync(string userId, PurchasePassDto dto, CancellationToken cancellationToken = default)
    {
        var validFrom = DateTimeUtilities.AsUtc(dto.ValidFrom);
        var validUntil = DateTimeUtilities.AsUtc(dto.ValidUntil);
        var normalizedCategory = NormalizeCategory(dto.Category);

        if (normalizedCategory is not ("General" or "Day"))
            throw new ArgumentException("Categoria abonamentului trebuie sa fie General sau Day.");

        if (validUntil < validFrom)
            throw new ArgumentException("Perioada abonamentului este invalida.");

        if (normalizedCategory == "Day" && validFrom.Date != validUntil.Date)
            throw new ArgumentException("Abonamentul Day trebuie cumparat pentru o singura zi.");

        if (dto.Price < 0)
            throw new ArgumentException("Pretul nu poate fi negativ.");

        var hasGeneralPass = await _unitOfWork.TicketPasses.Query()
            .AnyAsync(pass => pass.UserId == userId && pass.Category == "General" && pass.Status == "Confirmed", cancellationToken);
        if (hasGeneralPass)
            throw new InvalidOperationException("Ai deja un abonament general activ. Abonamentele sunt legate de contul cumparatorului si nu pot fi cumparate in dublu exemplar.");

        var paid = await _payment.ProcessPaymentAsync(dto.CardNumber, dto.CardExpiration, dto.Cvv, dto.Price, cancellationToken);
        if (!paid)
        {
            _logger.LogWarning("Rejected pass purchase for user {UserId}: payment mock refused the transaction", userId);
            throw new InvalidOperationException("Plata mock a fost refuzata.");
        }

        var pass = new TicketPass
        {
            UserId = userId,
            Category = normalizedCategory,
            ValidFrom = validFrom,
            ValidUntil = validUntil,
            Price = dto.Price,
            Status = "Confirmed",
            PurchasedAt = DateTime.UtcNow
        };

        await _unitOfWork.TicketPasses.AddAsync(pass, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Created ticket pass {TicketPassId} for user {UserId}", pass.Id, userId);
        return pass;
    }

    private static string NormalizeCategory(string category)
    {
        var value = category.Trim().ToUpperInvariant();
        return value switch
        {
            "GENERAL" => "General",
            "DAY" or "DAY PASS" or "DAY_PASS" => "Day",
            _ => category.Trim()
        };
    }
}
