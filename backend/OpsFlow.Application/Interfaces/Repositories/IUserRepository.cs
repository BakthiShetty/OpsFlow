using OpsFlow.Domain.Entities;

namespace OpsFlow.Application.Interfaces.Repositories;

public interface IUserRepository
{
    Task<IEnumerable<User>> GetAllAsync();
}