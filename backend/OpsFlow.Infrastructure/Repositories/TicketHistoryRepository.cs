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

    public async Task<int> AddAsync(TicketHistory history)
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

        return await connection.QuerySingleAsync<int>(sql, history);
    }
}