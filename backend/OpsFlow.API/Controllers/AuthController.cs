using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using OpsFlow.API.Models.Requests;
using OpsFlow.API.Models.Responses;
using OpsFlow.Application.Interfaces;
using OpsFlow.Application.Interfaces.Repositories;
using OpsFlow.Domain.Entities;
using System.Linq;
namespace OpsFlow.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IRefreshTokenService _refreshTokenService;
    private readonly IConfiguration _configuration;

    public AuthController(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwtTokenService,
        IRefreshTokenRepository refreshTokenRepository,
        IRefreshTokenService refreshTokenService,
        IConfiguration configuration)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
        _refreshTokenRepository = refreshTokenRepository;
        _refreshTokenService = refreshTokenService;
        _configuration = configuration;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var user = await _userRepository.GetAuthenticationDetailsAsync(
            request.Email
        );

        if (user == null || !user.IsActive)
            return Unauthorized("Invalid email or password.");

        var isPasswordValid = _passwordHasher.VerifyPassword(
            request.Password,
            user.PasswordHash
        );

        if (!isPasswordValid)
            return Unauthorized("Invalid email or password.");

        var response = await GenerateTokensAsync(user);

        return Ok(response);
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(RefreshTokenRequest request)
    {
        var tokenHash = _refreshTokenService.HashToken(
            request.RefreshToken
        );

        var storedToken = await _refreshTokenRepository.GetByTokenHashAsync(
            tokenHash
        );

        if (storedToken == null ||
            storedToken.RevokedAt != null ||
            storedToken.ExpiresAt <= DateTime.UtcNow)
        {
            return Unauthorized("Invalid or expired refresh token.");
        }

        var user = await _userRepository.GetByIdAsync(storedToken.UserId);

        if (user == null || !user.IsActive)
            return Unauthorized("User is inactive or does not exist.");

        // Revoke the old refresh token before issuing a new one.
        var revoked = await _refreshTokenRepository.RevokeAsync(
            storedToken.RefreshTokenId
        );

        if (!revoked)
            return Unauthorized("Refresh token is no longer valid.");

        var authenticationDetails = new UserAuthenticationDetails
        {
            UserId = user.UserId,
            FullName = user.FullName,
            Email = user.Email,
            IsActive = user.IsActive
        };

        var response = await GenerateTokensAsync(authenticationDetails);

        return Ok(response);
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(RefreshTokenRequest request)
    {
        var tokenHash = _refreshTokenService.HashToken(
            request.RefreshToken
        );

        var storedToken = await _refreshTokenRepository.GetByTokenHashAsync(
            tokenHash
        );

        if (storedToken == null || storedToken.RevokedAt != null)
            return NoContent();

        await _refreshTokenRepository.RevokeAsync(
            storedToken.RefreshTokenId
        );

        return NoContent();
    }

    private async Task<LoginResponse> GenerateTokensAsync(
        UserAuthenticationDetails user)
    {
        var roles = await _userRepository.GetUserRolesAsync(user.UserId);

        var accessTokenMinutes = int.Parse(
            _configuration["Jwt:AccessTokenMinutes"] ?? "15"
        );

        var refreshTokenDays = int.Parse(
            _configuration["Jwt:RefreshTokenDays"] ?? "7"
        );

        var accessTokenExpiry = DateTime.UtcNow.AddMinutes(
            accessTokenMinutes
        );

        var refreshTokenExpiry = DateTime.UtcNow.AddDays(
            refreshTokenDays
        );

        var accessToken = _jwtTokenService.GenerateAccessToken(
            user,
            roles,
            accessTokenExpiry
        );

        var refreshToken = _refreshTokenService.GenerateToken();

        var refreshTokenEntity = new RefreshToken
        {
            UserId = user.UserId,
            TokenHash = _refreshTokenService.HashToken(refreshToken),
            ExpiresAt = refreshTokenExpiry,
            CreatedAt = DateTime.UtcNow
        };

        await _refreshTokenRepository.CreateAsync(refreshTokenEntity);

      return new LoginResponse
{
    UserId = user.UserId,
    FullName = user.FullName,
    Email = user.Email,
    Roles = roles.Select(role => role.RoleName).ToList(),
    AccessToken = accessToken,
    ExpiresAt = accessTokenExpiry,
    RefreshToken = refreshToken,
    RefreshTokenExpiresAt = refreshTokenExpiry
};
    }
}