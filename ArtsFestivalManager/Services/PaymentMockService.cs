namespace ArtsFestivalManager.Services;

public interface IPaymentMockService
{
    Task<bool> ProcessPaymentAsync(string cardNumber, string cardExpiration, string cvv, decimal amount, CancellationToken cancellationToken = default);
}

public class PaymentMockService : IPaymentMockService
{
    public async Task<bool> ProcessPaymentAsync(string cardNumber, string cardExpiration, string cvv, decimal amount, CancellationToken cancellationToken = default)
    {
        await Task.Delay(400, cancellationToken);
        return !string.IsNullOrWhiteSpace(cardNumber)
            && IsValidExpiration(cardExpiration)
            && !string.IsNullOrWhiteSpace(cvv)
            && !cardNumber.EndsWith("0000", StringComparison.Ordinal);
    }

    private static bool IsValidExpiration(string value)
    {
        var parts = value.Trim().Split('/', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length != 2 || !int.TryParse(parts[0], out var month) || !int.TryParse(parts[1], out var year))
            return false;

        if (month is < 1 or > 12)
            return false;

        if (year < 100)
            year += 2000;

        var expirationDate = new DateTime(year, month, DateTime.DaysInMonth(year, month));
        return expirationDate >= DateTime.UtcNow.Date;
    }
}
