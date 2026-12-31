using Dapper;
using OpsFlow.Application.Interfaces.Repositories;
using OpsFlow.Domain.Entities;
using OpsFlow.Infrastructure.Data;
using OpsFlow.Application.DTOs.Common;

namespace OpsFlow.Infrastructure.Repositories;

public class TicketRepository : ITicketRepository
{
    private readonly SqlConnectionFactory _connectionFactory;

    public TicketRepository(SqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<int> CreateAsync(Ticket ticket)
    {
        await using var connection =
            _connectionFactory.CreateConnection();

        await connection.OpenAsync();

        const string sql = @"
            INSERT INTO Tickets
            (
                Title, Description, CreatedByUserId,
                AssignedToUserId, CategoryId, PriorityId,
                StatusId, CreatedAt, UpdatedAt, ResolvedAt
            )
            OUTPUT INSERTED.TicketId
            VALUES
            (
                @Title, @Description, @CreatedByUserId,
                @AssignedToUserId, @CategoryId, @PriorityId,
                @StatusId, @CreatedAt, @UpdatedAt, @ResolvedAt
            );";

        return await connection.ExecuteScalarAsync<int>(sql, ticket);
    }

    public async Task<int?> GetStatusIdByNameAsync(string statusName)
    {
        await using var connection =
            _connectionFactory.CreateConnection();

        const string sql = @"
            SELECT StatusId
            FROM TicketStatuses
            WHERE StatusName = @StatusName;";

        return await connection.QuerySingleOrDefaultAsync<int?>(
            sql,
            new { StatusName = statusName }
        );
    }

    public async Task<Ticket?> GetByIdAsync(int ticketId)
{
    await using var connection =
        _connectionFactory.CreateConnection();

    const string sql = @"
        SELECT
            t.TicketId,
            t.Title,
            t.Description,
            t.CreatedByUserId,
            creator.FullName AS CreatedByName,
            t.AssignedToUserId,
            assignee.FullName AS AssignedToName,
            t.CategoryId,
            t.PriorityId,
            t.StatusId,
            t.CreatedAt,
            t.UpdatedAt,
            t.ResolvedAt
        FROM Tickets t
        LEFT JOIN Users creator
            ON t.CreatedByUserId = creator.UserId
        LEFT JOIN Users assignee
            ON t.AssignedToUserId = assignee.UserId
        WHERE t.TicketId = @TicketId;";

    return await connection.QuerySingleOrDefaultAsync<Ticket>(
        sql,
        new { TicketId = ticketId }
    );
}

    public async Task<IEnumerable<Ticket>> GetAllAsync()
    {
        await using var connection =
            _connectionFactory.CreateConnection();

        const string sql = @"
            SELECT
                TicketId, Title, Description, CreatedByUserId,
                AssignedToUserId, CategoryId, PriorityId,
                StatusId, CreatedAt, UpdatedAt, ResolvedAt
            FROM Tickets
            ORDER BY CreatedAt DESC;";

        return await connection.QueryAsync<Ticket>(sql);
    }

    public async Task<bool> UpdateAsync(Ticket ticket)
    {
        await using var connection =
            _connectionFactory.CreateConnection();

        const string sql = @"
            UPDATE Tickets
            SET
                Title = @Title,
                Description = @Description,
                CategoryId = @CategoryId,
                PriorityId = @PriorityId,
                UpdatedAt = @UpdatedAt
            WHERE TicketId = @TicketId;";

        var rowsAffected = await connection.ExecuteAsync(sql, ticket);

        return rowsAffected > 0;
    }

    public async Task<bool> UpdateAssignmentAsync(Ticket ticket)
    {
        await using var connection =
            _connectionFactory.CreateConnection();

        const string sql = @"
            UPDATE Tickets
            SET
                AssignedToUserId = @AssignedToUserId,
                StatusId = @StatusId,
                UpdatedAt = @UpdatedAt
            WHERE TicketId = @TicketId;";

        var rowsAffected = await connection.ExecuteAsync(sql, ticket);

        return rowsAffected > 0;
    }

    public async Task<IEnumerable<Ticket>> GetByAssignedUserIdAsync(int userId)
{
    await using var connection =
        _connectionFactory.CreateConnection();

    const string sql = @"
        SELECT
            TicketId,
            Title,
            Description,
            CreatedByUserId,
            AssignedToUserId,
            CategoryId,
            PriorityId,
            StatusId,
            CreatedAt,
            UpdatedAt,
            ResolvedAt
        FROM Tickets
        WHERE AssignedToUserId = @UserId
        ORDER BY CreatedAt DESC;";

    return await connection.QueryAsync<Ticket>(
        sql,
        new { UserId = userId }
    );
}
public async Task<string?> GetStatusNameByIdAsync(int statusId)
{
    using var connection = _connectionFactory.CreateConnection();

    const string sql = @"
        SELECT StatusName
        FROM TicketStatuses
        WHERE StatusId = @StatusId";

    return await connection.QuerySingleOrDefaultAsync<string>(
        sql,
        new { StatusId = statusId }
    );
}

public async Task<bool> UpdateStatusAsync(Ticket ticket)
{
    using var connection = _connectionFactory.CreateConnection();

    const string sql = @"
        UPDATE Tickets
        SET StatusId = @StatusId,
            UpdatedAt = @UpdatedAt,
            ResolvedAt = @ResolvedAt
        WHERE TicketId = @TicketId";

    var rowsAffected = await connection.ExecuteAsync(sql, ticket);

    return rowsAffected > 0;
}

    public async Task<int> AddCommentAsync(TicketComment comment)
{
    using var connection = _connectionFactory.CreateConnection();

    const string sql = @"
        INSERT INTO TicketComments
        (
            TicketId,
            UserId,
            CommentText,
            CreatedAt
        )
        VALUES
        (
            @TicketId,
            @UserId,
            @CommentText,
            @CreatedAt
        );

        SELECT CAST(SCOPE_IDENTITY() AS INT);";

    return await connection.QuerySingleAsync<int>(sql, comment);
}

public async Task<IEnumerable<TicketComment>> GetCommentsByTicketIdAsync(
    int ticketId)
{
    using var connection = _connectionFactory.CreateConnection();

    const string sql = @"
        SELECT
            c.CommentId,
            c.TicketId,
            c.UserId,
            u.FullName AS UserName,
            c.CommentText,
            c.CreatedAt
        FROM TicketComments c
        LEFT JOIN Users u
            ON c.UserId = u.UserId
        WHERE c.TicketId = @TicketId
        ORDER BY c.CreatedAt ASC";

    return await connection.QueryAsync<TicketComment>(
        sql,
        new { TicketId = ticketId }
    );
}

public async Task<PagedResult<Ticket>> GetFilteredAsync(
    string? search,
    int? statusId,
    int? priorityId,
    int? categoryId,
    int pageNumber,
    int pageSize)
{
    using var connection = _connectionFactory.CreateConnection();

    pageNumber = Math.Max(pageNumber, 1);
    pageSize = Math.Clamp(pageSize, 1, 100);

    var offset = (pageNumber - 1) * pageSize;

    const string sql = @"
        SELECT COUNT(*)
        FROM Tickets
        WHERE
            (@Search IS NULL OR Title LIKE '%' + @Search + '%')
            AND (@StatusId IS NULL OR StatusId = @StatusId)
            AND (@PriorityId IS NULL OR PriorityId = @PriorityId)
            AND (@CategoryId IS NULL OR CategoryId = @CategoryId);

        SELECT
            TicketId,
            Title,
            Description,
            CreatedByUserId,
            AssignedToUserId,
            CategoryId,
            PriorityId,
            StatusId,
            CreatedAt,
            UpdatedAt,
            ResolvedAt
        FROM Tickets
        WHERE
            (@Search IS NULL OR Title LIKE '%' + @Search + '%')
            AND (@StatusId IS NULL OR StatusId = @StatusId)
            AND (@PriorityId IS NULL OR PriorityId = @PriorityId)
            AND (@CategoryId IS NULL OR CategoryId = @CategoryId)
        ORDER BY CreatedAt DESC, TicketId DESC
        OFFSET @Offset ROWS
        FETCH NEXT @PageSize ROWS ONLY;";

    var parameters = new
    {
        Search = string.IsNullOrWhiteSpace(search) ? null : search,
        StatusId = statusId,
        PriorityId = priorityId,
        CategoryId = categoryId,
        Offset = offset,
        PageSize = pageSize
    };

    using var result = await connection.QueryMultipleAsync(sql, parameters);

    var totalCount = await result.ReadSingleAsync<int>();
    var tickets = await result.ReadAsync<Ticket>();

    return new PagedResult<Ticket>
    {
        Items = tickets,
        TotalCount = totalCount,
        PageNumber = pageNumber,
        PageSize = pageSize
    };

}
}