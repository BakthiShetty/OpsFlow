using MediatR;
using OpsFlow.Application.DTOs;
using OpsFlow.Application.Interfaces.Repositories;
using OpsFlow.Application.Queries.Dashboard;

namespace OpsFlow.Application.Handlers.Dashboard;

public class GetDashboardStatsQueryHandler
    : IRequestHandler<GetDashboardStatsQuery, DashboardStats>
{
    private readonly IDashboardRepository _dashboardRepository;

    public GetDashboardStatsQueryHandler(
        IDashboardRepository dashboardRepository)
    {
        _dashboardRepository = dashboardRepository;
    }

    public async Task<DashboardStats> Handle(
        GetDashboardStatsQuery request,
        CancellationToken cancellationToken)
    {
        return await _dashboardRepository.GetDashboardStatsAsync();
    }
}