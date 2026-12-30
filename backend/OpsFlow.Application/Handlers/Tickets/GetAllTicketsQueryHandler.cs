using MediatR;
using OpsFlow.Application.Interfaces.Repositories;
using OpsFlow.Application.Queries.Tickets;
using OpsFlow.Domain.Entities;

namespace OpsFlow.Application.Handlers.Tickets;

public class GetAllTicketsQueryHandler
    : IRequestHandler<GetAllTicketsQuery, IEnumerable<Ticket>>
{
    private readonly ITicketRepository _ticketRepository;

    public GetAllTicketsQueryHandler(
        ITicketRepository ticketRepository)
    {
        _ticketRepository = ticketRepository;
    }

    public async Task<IEnumerable<Ticket>> Handle(
        GetAllTicketsQuery request,
        CancellationToken cancellationToken)
    {
        return await _ticketRepository.GetAllAsync();
    }
}