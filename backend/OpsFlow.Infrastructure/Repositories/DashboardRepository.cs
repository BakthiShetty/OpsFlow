using Dapper;
using OpsFlow.Application.DTOs;
using OpsFlow.Application.Interfaces.Repositories;
using OpsFlow.Infrastructure.Data;

namespace OpsFlow.Infrastructure.Repositories;

public class DashboardRepository : IDashboardRepository
{
    private readonly SqlConnectionFactory _connectionFactory;

    public DashboardRepository(SqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<DashboardStats> GetDashboardStatsAsync()
    {
        using var connection = _connectionFactory.CreateConnection();

        const string sql = @"
            SELECT
                COUNT(*) AS TotalTickets,
                SUM(CASE WHEN s.StatusName = 'Open' THEN 1 ELSE 0 END) AS OpenTickets,
                SUM(CASE WHEN s.StatusName = 'Assigned' THEN 1 ELSE 0 END) AS AssignedTickets,
                SUM(CASE WHEN s.StatusName = 'In Progress' THEN 1 ELSE 0 END) AS InProgressTickets,
                SUM(CASE WHEN s.StatusName = 'Resolved' THEN 1 ELSE 0 END) AS ResolvedTickets,
                SUM(CASE WHEN s.StatusName = 'Closed' THEN 1 ELSE 0 END) AS ClosedTickets
            FROM Tickets t
            INNER JOIN TicketStatuses s ON t.StatusId = s.StatusId";

        return await connection.QuerySingleAsync<DashboardStats>(sql);
    }
}