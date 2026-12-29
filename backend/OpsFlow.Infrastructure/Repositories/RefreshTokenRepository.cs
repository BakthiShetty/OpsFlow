using Dapper;
using OpsFlow.Application.Interfaces.Repositories;
using OpsFlow.Domain.Entities;
using OpsFlow.Infrastructure.Data;

namespace OpsFlow.Infrastructure.Repositories;

public class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly SqlConnectionFactory _connectionFactory;

    public RefreshTokenRepository(SqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task CreateAsync(RefreshToken refreshToken)
    {
        const string sql = """
            INSERT INTO RefreshTokens
            (
                UserId,
                TokenHash,
                ExpiresAt,
                CreatedAt
            )
            VALUES
            (
                @UserId,
                @TokenHash,
                @ExpiresAt,
                @CreatedAt
            );
            """;

        await using var connection = _connectionFactory.CreateConnection();

        await connection.ExecuteAsync(sql, refreshToken);
    }

    public async Task<RefreshToken?> GetByTokenHashAsync(string tokenHash)
    {
        const string sql = """
            SELECT
                RefreshTokenId,
                UserId,
                TokenHash,
                ExpiresAt,
                CreatedAt,
                RevokedAt
            FROM RefreshTokens
            WHERE TokenHash = @TokenHash;
            """;

        await using var connection = _connectionFactory.CreateConnection();

        return await connection.QuerySingleOrDefaultAsync<RefreshToken>(
            sql,
            new { TokenHash = tokenHash }
        );
    }

    public async Task<bool> RevokeAsync(int refreshTokenId)
    {
        const string sql = """
            UPDATE RefreshTokens
            SET RevokedAt = GETUTCDATE()
            WHERE RefreshTokenId = @RefreshTokenId
              AND RevokedAt IS NULL;
            """;

        await using var connection = _connectionFactory.CreateConnection();

        var rowsAffected = await connection.ExecuteAsync(
            sql,
            new { RefreshTokenId = refreshTokenId }
        );

        return rowsAffected > 0;
    }
}