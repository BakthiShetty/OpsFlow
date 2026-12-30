using MediatR;
using OpsFlow.Application.Queries.Tickets;
using OpsFlow.Application.Interfaces.Repositories;
using OpsFlow.Domain.Entities;

namespace OpsFlow.Application.Handlers.Tickets;

public class GetTicketHistoryQueryHandler
    : IRequestHandler<GetTicketHistoryQuery, IEnumerable<TicketHistory>>
{
    private readonly ITicketHistoryRepository _historyRepository;

    public GetTicketHistoryQueryHandler(
        ITicketHistoryRepository historyRepository)
    {
        _historyRepository = historyRepository;
    }

    public async Task<IEnumerable<TicketHistory>> Handle(
        GetTicketHistoryQuery request,
        CancellationToken cancellationToken)
    {
        return await _historyRepository.GetByTicketIdAsync(request.TicketId);
    }
}