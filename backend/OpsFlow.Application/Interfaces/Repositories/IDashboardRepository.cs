using OpsFlow.Application.DTOs;

namespace OpsFlow.Application.Interfaces.Repositories;

public interface IDashboardRepository
{
    Task<DashboardStats> GetDashboardStatsAsync();
}