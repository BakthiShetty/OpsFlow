using Dapper;
using OpsFlow.Application.Interfaces.Repositories;
using OpsFlow.Domain.Entities;
using OpsFlow.Infrastructure.Data;

namespace OpsFlow.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly SqlConnectionFactory _connectionFactory;

    public UserRepository(SqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<User>> GetAllAsync()
    {
        const string sql = """
            SELECT
                UserId,
                FullName,
                Email,
                IsActive,
                CreatedAt
            FROM Users
            ORDER BY UserId;
            """;

        await using var connection = _connectionFactory.CreateConnection();

        var users = await connection.QueryAsync<User>(sql);

        return users;
    }
}