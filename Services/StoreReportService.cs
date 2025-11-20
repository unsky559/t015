using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Dtos;

namespace WebApplication1.Services;

public class StoreReportService(StoreDbContext dbContext) : IStoreReportService
{
    public async Task<IReadOnlyCollection<BirthdayCustomerDto>> GetBirthdayCustomersAsync(
        DateOnly date,
        CancellationToken cancellationToken)
    {
        var customers = await dbContext.Customers
            .AsNoTracking()
            .Where(c => c.BirthDate.Month == date.Month && c.BirthDate.Day == date.Day)
            .OrderBy(c => c.FullName)
            .Select(c => new BirthdayCustomerDto(c.Id, c.FullName))
            .ToListAsync(cancellationToken);

        return customers;
    }

    public async Task<IReadOnlyCollection<RecentBuyerDto>> GetRecentBuyersAsync(
        int days,
        CancellationToken cancellationToken)
    {
        if (days <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(days), "Кількість днів має бути додатньою.");
        }

        var startDate = DateTime.UtcNow.Date.AddDays(-days);

        var buyers = await dbContext.Purchases
            .AsNoTracking()
            .Where(p => p.PurchasedAt >= startDate)
            .GroupBy(p => new { p.CustomerId, p.Customer.FullName })
            .Select(g => new RecentBuyerDto(
                g.Key.CustomerId,
                g.Key.FullName,
                g.Max(p => p.PurchasedAt)))
            .OrderByDescending(b => b.LastPurchaseDate)
            .ToListAsync(cancellationToken);

        return buyers;
    }

    public async Task<IReadOnlyCollection<CategoryStatDto>> GetCustomerCategoryStatsAsync(
        int customerId,
        CancellationToken cancellationToken)
    {
        var exists = await dbContext.Customers
            .AsNoTracking()
            .AnyAsync(c => c.Id == customerId, cancellationToken);

        if (!exists)
        {
            throw new InvalidOperationException($"Клієнта з id={customerId} не знайдено.");
        }

        var stats = await dbContext.PurchaseItems
            .AsNoTracking()
            .Where(i => i.Purchase.CustomerId == customerId)
            .GroupBy(i => i.Product.Category)
            .Select(g => new CategoryStatDto(g.Key, g.Sum(i => i.Quantity)))
            .OrderByDescending(s => s.Quantity)
            .ThenBy(s => s.Category)
            .ToListAsync(cancellationToken);

        return stats;
    }
}

