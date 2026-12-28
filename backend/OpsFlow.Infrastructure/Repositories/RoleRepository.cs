using Dapper;
using OpsFlow.Application.Interfaces.Repositories;
using OpsFlow.Domain.Entities;
using OpsFlow.Infrastructure.Data;

namespace OpsFlow.Infrastructure.Repositories;

public class RoleRepository : IRoleRepository
{
    private readonly SqlConnectionFactory _connectionFactory;

    public RoleRepository(SqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<Role>> GetAllAsync()
    {
        const string sql = """
            SELECT
                RoleId,
                RoleName
            FROM Roles
            ORDER BY RoleId;
            """;

        await using var connection = _connectionFactory.CreateConnection();

        var roles = await connection.QueryAsync<Role>(sql);

        return roles;
    }
}