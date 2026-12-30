using OpsFlow.Domain.Entities;

namespace OpsFlow.Application.Interfaces.Repositories;

public interface ITicketHistoryRepository
{
    Task AddAsync(TicketHistory history);
    Task<IEnumerable<TicketHistory>> GetByTicketIdAsync(int ticketId);
}