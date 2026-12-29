using OpsFlow.Domain.Entities;

namespace OpsFlow.Application.Interfaces.Repositories;

public interface IUserRepository
{
    Task<IEnumerable<User>> GetAllAsync();

    Task<User> CreateAsync(User user, string passwordHash);

    Task<User?> GetByIdAsync(int userId);

    Task<User?> UpdateAsync(int userId, User user);

    Task<User?> DeactivateAsync(int userId);

    Task<bool> AssignRoleAsync(int userId, int roleId);

    Task<bool> RemoveRoleAsync(int userId, int roleId);

    Task<IEnumerable<Role>> GetUserRolesAsync(int userId);
    Task<User?> GetByEmailAsync(string email);

    Task<UserAuthenticationDetails?> GetAuthenticationDetailsAsync(string email);
}