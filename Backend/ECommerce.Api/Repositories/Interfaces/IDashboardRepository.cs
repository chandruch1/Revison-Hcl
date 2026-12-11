using ECommerce.Api.DTOs.Dashboard;

namespace ECommerce.Api.Repositories.Interfaces;

public interface IDashboardRepository
{
    Task<DashboardSummary> GetSummaryAsync(CancellationToken cancellationToken);
}
