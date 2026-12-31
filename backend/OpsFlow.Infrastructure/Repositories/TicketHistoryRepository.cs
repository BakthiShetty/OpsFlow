using Dapper;
using OpsFlow.Application.Interfaces.Repositories;
using OpsFlow.Domain.Entities;
using OpsFlow.Infrastructure.Data;

namespace OpsFlow.Infrastructure.Repositories;

public class TicketHistoryRepository : ITicketHistoryRepository
{
    private readonly SqlConnectionFactory _connectionFactory;

    public TicketHistoryRepository(SqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task AddAsync(TicketHistory history)
    {
        using var connection = _connectionFactory.CreateConnection();

        const string sql = @"
            INSERT INTO TicketHistory
            (
                TicketId,
                ChangedByUserId,
                FieldChanged,
                OldValue,
                NewValue,
                ChangedAt
            )
            VALUES
            (
                @TicketId,
                @ChangedByUserId,
                @FieldChanged,
                @OldValue,
                @NewValue,
                @ChangedAt
            );

            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        await connection.QuerySingleAsync<int>(sql, history);
    }

           public async Task<IEnumerable<TicketHistory>> GetByTicketIdAsync(
    int ticketId)
{
    using var connection = _connectionFactory.CreateConnection();

    const string sql = @"
        SELECT
            h.HistoryId,
            h.TicketId,
            h.ChangedByUserId,
            u.FullName AS ChangedByName,
            h.FieldChanged,
            h.OldValue,
            h.NewValue,
            h.ChangedAt
        FROM TicketHistory h
        LEFT JOIN Users u
            ON h.ChangedByUserId = u.UserId
        WHERE h.TicketId = @TicketId
        ORDER BY h.ChangedAt DESC";

    return await connection.QueryAsync<TicketHistory>(
        sql,
        new { TicketId = ticketId }
    );
}
}