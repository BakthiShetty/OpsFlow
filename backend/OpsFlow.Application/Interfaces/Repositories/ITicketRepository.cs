using OpsFlow.Domain.Entities;
using OpsFlow.Application.DTOs.Common;

namespace OpsFlow.Application.Interfaces.Repositories;

public interface ITicketRepository
{
    Task<int> CreateAsync(Ticket ticket);

    Task<int?> GetStatusIdByNameAsync(string statusName);

    Task<Ticket?> GetByIdAsync(int ticketId);

    Task<IEnumerable<Ticket>> GetAllAsync();

    Task<bool> UpdateAsync(Ticket ticket);

    Task<bool> UpdateAssignmentAsync(Ticket ticket);

    Task<IEnumerable<Ticket>> GetByAssignedUserIdAsync(int userId);

    Task<string?> GetStatusNameByIdAsync(int statusId);

    Task<bool> UpdateStatusAsync(Ticket ticket);

    Task<int> AddCommentAsync(TicketComment comment);

    Task<IEnumerable<TicketComment>> GetCommentsByTicketIdAsync(int ticketId);

    Task<PagedResult<Ticket>> GetFilteredAsync(
    string? search,
    int? statusId,
    int? priorityId,
    int? categoryId,
    int pageNumber,
    int pageSize);
}