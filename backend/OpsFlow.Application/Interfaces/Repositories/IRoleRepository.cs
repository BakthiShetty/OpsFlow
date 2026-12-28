using OpsFlow.Domain.Entities;

namespace OpsFlow.Application.Interfaces.Repositories;

public interface IRoleRepository
{
    Task<IEnumerable<Role>> GetAllAsync();
}