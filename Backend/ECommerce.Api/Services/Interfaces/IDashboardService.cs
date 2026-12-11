using ECommerce.Api.DTOs.Dashboard;

namespace ECommerce.Api.Services.Interfaces;

public interface IDashboardService
{
    Task<DashboardSummary> GetSummaryAsync(CancellationToken cancellationToken);
}
