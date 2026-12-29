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

    public async Task<User> CreateAsync(User user, string passwordHash)
    {
        const string sql = """
            INSERT INTO Users (FullName, Email, PasswordHash)
            OUTPUT
                INSERTED.UserId,
                INSERTED.FullName,
                INSERTED.Email,
                INSERTED.IsActive,
                INSERTED.CreatedAt
            VALUES (@FullName, @Email, @PasswordHash);
            """;

        await using var connection = _connectionFactory.CreateConnection();

        var createdUser = await connection.QuerySingleAsync<User>(
            sql,
            new
            {
                user.FullName,
                user.Email,
                PasswordHash = passwordHash
            });

        return createdUser;
    }

        public async Task<User?> GetByIdAsync(int userId)
    {
        const string sql = """
            SELECT
                UserId,
                FullName,
                Email,
                IsActive,
                CreatedAt
            FROM Users
            WHERE UserId = @UserId;
            """;

        await using var connection = _connectionFactory.CreateConnection();

        var user = await connection.QuerySingleOrDefaultAsync<User>(
            sql,
            new { UserId = userId });

        return user;
    }

        public async Task<User?> UpdateAsync(int userId, User user)
    {
        const string sql = """
            UPDATE Users
            SET
                FullName = @FullName,
                Email = @Email,
                IsActive = @IsActive
            OUTPUT
                INSERTED.UserId,
                INSERTED.FullName,
                INSERTED.Email,
                INSERTED.IsActive,
                INSERTED.CreatedAt
            WHERE UserId = @UserId;
            """;

        await using var connection = _connectionFactory.CreateConnection();

        var updatedUser = await connection.QuerySingleOrDefaultAsync<User>(
            sql,
            new
            {
                UserId = userId,
                user.FullName,
                user.Email,
                user.IsActive
            });

        return updatedUser;
    }

            public async Task<User?> DeactivateAsync(int userId)
        {
            const string sql = """
                UPDATE Users
                SET IsActive = 0
                OUTPUT
                    INSERTED.UserId,
                    INSERTED.FullName,
                    INSERTED.Email,
                    INSERTED.IsActive,
                    INSERTED.CreatedAt
                WHERE UserId = @UserId
                AND IsActive = 1;
                """;

            await using var connection = _connectionFactory.CreateConnection();

            var deactivatedUser = await connection.QuerySingleOrDefaultAsync<User>(
                sql,
                new { UserId = userId });

            return deactivatedUser;
        }

        public async Task<bool> AssignRoleAsync(int userId, int roleId)
        {
            const string sql = """
                IF NOT EXISTS (
                    SELECT 1
                    FROM UserRoles
                    WHERE UserId = @UserId
                    AND RoleId = @RoleId
                )
                BEGIN
                    INSERT INTO UserRoles (UserId, RoleId)
                    VALUES (@UserId, @RoleId);

                    SELECT 1;
                END
                ELSE
                BEGIN
                    SELECT 0;
                END
                """;

            await using var connection = _connectionFactory.CreateConnection();

            var result = await connection.ExecuteScalarAsync<int>(
                sql,
                new { UserId = userId, RoleId = roleId }
            );

            return result == 1;
        }

        public async Task<bool> RemoveRoleAsync(int userId, int roleId)
        {
            const string sql = """
                DELETE FROM UserRoles
                WHERE UserId = @UserId
                AND RoleId = @RoleId;

                SELECT @@ROWCOUNT;
                """;

            await using var connection = _connectionFactory.CreateConnection();

            var rowsAffected = await connection.ExecuteScalarAsync<int>(
                sql,
                new { UserId = userId, RoleId = roleId }
            );

            return rowsAffected > 0;
        }

        public async Task<IEnumerable<Role>> GetUserRolesAsync(int userId)
        {
            const string sql = """
                SELECT
                    r.RoleId,
                    r.RoleName
                FROM UserRoles ur
                INNER JOIN Roles r
                    ON ur.RoleId = r.RoleId
                WHERE ur.UserId = @UserId
                ORDER BY r.RoleId;
                """;

            await using var connection = _connectionFactory.CreateConnection();

            var roles = await connection.QueryAsync<Role>(
                sql,
                new { UserId = userId }
            );

            return roles;
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            const string sql = """
                SELECT
                    UserId,
                    FullName,
                    Email,
                    IsActive,
                    CreatedAt
                FROM Users
                WHERE Email = @Email;
                """;

            await using var connection = _connectionFactory.CreateConnection();

            return await connection.QuerySingleOrDefaultAsync<User>(
                sql,
                new { Email = email }
            );
        }

        public async Task<UserAuthenticationDetails?> GetAuthenticationDetailsAsync(string email)
    {
        const string sql = """
            SELECT
                UserId,
                FullName,
                Email,
                PasswordHash,
                IsActive
            FROM Users
            WHERE Email = @Email;
            """;

        await using var connection = _connectionFactory.CreateConnection();

        return await connection.QuerySingleOrDefaultAsync<UserAuthenticationDetails>(
            sql,
            new { Email = email }
        );
    }
}