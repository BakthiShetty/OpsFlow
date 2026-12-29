using OpsFlow.Domain.Entities;

namespace OpsFlow.Application.Interfaces.Repositories;

public interface ITicketRepository
{
    Task<int> CreateAsync(Ticket ticket);

    Task<int?> GetStatusIdByNameAsync(string statusName);
}