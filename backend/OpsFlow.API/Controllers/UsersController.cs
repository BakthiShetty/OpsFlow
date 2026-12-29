using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using OpsFlow.API.Models.Requests;
using OpsFlow.Application.Interfaces;
using OpsFlow.Application.Interfaces.Repositories;
using OpsFlow.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
namespace OpsFlow.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class UsersController : ControllerBase
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;

    private readonly IRoleRepository _roleRepository;

    public UsersController(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IRoleRepository roleRepository)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _roleRepository = roleRepository;
    }

    
    [HttpGet]
    public async Task<IActionResult> GetAllUsers()
    {
        var users = await _userRepository.GetAllAsync();

        return Ok(users);
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser(
        [FromBody] CreateUserRequest request)
    {
        var user = new User
        {
            FullName = request.FullName.Trim(),
            Email = request.Email.Trim().ToLowerInvariant()
        };

        var passwordHash = _passwordHasher.HashPassword(request.Password);

        try
        {
            var createdUser = await _userRepository.CreateAsync(
                user,
                passwordHash);

            return Created(
                $"/api/users/{createdUser.UserId}",
                createdUser);
        }
        catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
        {
            return Conflict(new
            {
                message = "A user with this email already exists."
            });
        }
    }

        [HttpGet("{id:int}")]
    public async Task<IActionResult> GetUserById(int id)
    {
        var user = await _userRepository.GetByIdAsync(id);

        if (user == null)
        {
            return NotFound(new
            {
                message = $"User with ID {id} was not found."
            });
        }

        return Ok(user);
    }

        [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateUser(
        int id,
        [FromBody] UpdateUserRequest request)
    {
        var user = new User
        {
            FullName = request.FullName.Trim(),
            Email = request.Email.Trim().ToLowerInvariant(),
            IsActive = request.IsActive
        };

        try
        {
            var updatedUser = await _userRepository.UpdateAsync(id, user);

            if (updatedUser == null)
            {
                return NotFound(new
                {
                    message = $"User with ID {id} was not found."
                });
            }

            return Ok(updatedUser);
        }
        catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
        {
            return Conflict(new
            {
                message = "A user with this email already exists."
            });
        }
    }

        [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        var deactivatedUser = await _userRepository.DeactivateAsync(id);

        if (deactivatedUser == null)
        {
            return NotFound(new
            {
                message = $"User with ID {id} was not found or is already inactive."
            });
        }

        return Ok(new
        {
            message = "User deactivated successfully.",
            user = deactivatedUser
        });
    }

    [HttpPost("{userId:int}/roles/{roleId:int}")]
public async Task<IActionResult> AssignRole(int userId, int roleId)
    {
        var user = await _userRepository.GetByIdAsync(userId);

        if (user == null)
            return NotFound("User not found.");

        var role = await _roleRepository.GetByIdAsync(roleId);

        if (role == null)
            return NotFound("Role not found.");

        var assigned = await _userRepository.AssignRoleAsync(userId, roleId);

        if (!assigned)
            return Conflict("This role is already assigned to the user.");

        return Ok("Role assigned successfully.");
    }

    [HttpDelete("{userId:int}/roles/{roleId:int}")]
        public async Task<IActionResult> RemoveRole(int userId, int roleId)
        {
            var user = await _userRepository.GetByIdAsync(userId);

            if (user == null)
                return NotFound("User not found.");

            var role = await _roleRepository.GetByIdAsync(roleId);

            if (role == null)
                return NotFound("Role not found.");

            var removed = await _userRepository.RemoveRoleAsync(userId, roleId);

            if (!removed)
                return NotFound("This role is not assigned to the user.");

            return Ok("Role removed successfully.");
        }

        [HttpGet("{userId:int}/roles")]
        public async Task<IActionResult> GetUserRoles(int userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);

            if (user == null)
                return NotFound("User not found.");

            var roles = await _userRepository.GetUserRolesAsync(userId);

            return Ok(roles);
        }
}