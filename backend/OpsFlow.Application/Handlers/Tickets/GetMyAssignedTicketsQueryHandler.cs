using MediatR;
using OpsFlow.Application.Interfaces.Repositories;
using OpsFlow.Application.Queries.Tickets;
using OpsFlow.Domain.Entities;

namespace OpsFlow.Application.Handlers.Tickets;

public class GetMyAssignedTicketsQueryHandler
    : IRequestHandler<GetMyAssignedTicketsQuery, IEnumerable<Ticket>>
{
    private readonly ITicketRepository _ticketRepository;

    public GetMyAssignedTicketsQueryHandler(
        ITicketRepository ticketRepository)
    {
        _ticketRepository = ticketRepository;
    }

    public async Task<IEnumerable<Ticket>> Handle(
        GetMyAssignedTicketsQuery request,
        CancellationToken cancellationToken)
    {
        return await _ticketRepository.GetByAssignedUserIdAsync(
            request.UserId
        );
    }
}