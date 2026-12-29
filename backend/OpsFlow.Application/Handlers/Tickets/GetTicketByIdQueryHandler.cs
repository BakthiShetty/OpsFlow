using MediatR;
using OpsFlow.Application.Interfaces.Repositories;
using OpsFlow.Application.Queries.Tickets;
using OpsFlow.Domain.Entities;

namespace OpsFlow.Application.Handlers.Tickets;

public class GetTicketByIdQueryHandler
    : IRequestHandler<GetTicketByIdQuery, Ticket?>
{
    private readonly ITicketRepository _ticketRepository;

    public GetTicketByIdQueryHandler(
        ITicketRepository ticketRepository)
    {
        _ticketRepository = ticketRepository;
    }

    public async Task<Ticket?> Handle(
        GetTicketByIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _ticketRepository.GetByIdAsync(
            request.TicketId
        );
    }
}