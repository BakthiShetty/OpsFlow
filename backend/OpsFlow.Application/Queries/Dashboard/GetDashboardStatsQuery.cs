using MediatR;
using OpsFlow.Application.DTOs;

namespace OpsFlow.Application.Queries.Dashboard;

public class GetDashboardStatsQuery : IRequest<DashboardStats>
{
}