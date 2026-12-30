using OpsFlow.Domain.Entities;

namespace OpsFlow.Application.Interfaces.Repositories;

public interface ITicketHistoryRepository
{
    Task<int> AddAsync(TicketHistory history);
}