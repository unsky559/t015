using WebApplication1.Dtos;

namespace WebApplication1.Services;

public interface IStoreReportService
{
    Task<IReadOnlyCollection<BirthdayCustomerDto>> GetBirthdayCustomersAsync(DateOnly date, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<RecentBuyerDto>> GetRecentBuyersAsync(int days, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<CategoryStatDto>> GetCustomerCategoryStatsAsync(int customerId, CancellationToken cancellationToken);
}

