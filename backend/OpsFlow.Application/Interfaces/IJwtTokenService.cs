using OpsFlow.Domain.Entities;

namespace OpsFlow.Application.Interfaces;

public interface IJwtTokenService
{
    string GenerateAccessToken(
        UserAuthenticationDetails user,
        IEnumerable<Role> roles,
        DateTime expiresAt
    );
}