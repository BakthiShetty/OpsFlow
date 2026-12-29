using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using OpsFlow.API.Models.Requests;
using OpsFlow.API.Models.Responses;
using OpsFlow.Application.Interfaces;
using OpsFlow.Application.Interfaces.Repositories;

namespace OpsFlow.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IConfiguration _configuration;

    public AuthController(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwtTokenService,
        IConfiguration configuration)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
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

        var roles = await _userRepository.GetUserRolesAsync(user.UserId);

        var tokenMinutes = int.Parse(
            _configuration["Jwt:AccessTokenMinutes"] ?? "15"
        );

        var expiresAt = DateTime.UtcNow.AddMinutes(tokenMinutes);

        var accessToken = _jwtTokenService.GenerateAccessToken(
            user,
            roles,
            expiresAt
        );

        var response = new LoginResponse
        {
            UserId = user.UserId,
            FullName = user.FullName,
            Email = user.Email,
            AccessToken = accessToken,
            ExpiresAt = expiresAt
        };

        return Ok(response);
    }
}