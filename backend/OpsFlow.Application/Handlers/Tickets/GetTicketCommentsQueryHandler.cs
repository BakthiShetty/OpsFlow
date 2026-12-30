using MediatR;
using OpsFlow.Application.Interfaces.Repositories;
using OpsFlow.Application.Queries.Tickets;
using OpsFlow.Domain.Entities;

namespace OpsFlow.Application.Handlers.Tickets;

public class GetTicketCommentsQueryHandler
    : IRequestHandler<GetTicketCommentsQuery, IEnumerable<TicketComment>>
{
    private readonly ITicketRepository _ticketRepository;

    public GetTicketCommentsQueryHandler(
        ITicketRepository ticketRepository)
    {
        _ticketRepository = ticketRepository;
    }

    public async Task<IEnumerable<TicketComment>> Handle(
        GetTicketCommentsQuery request,
        CancellationToken cancellationToken)
    {
        return await _ticketRepository.GetCommentsByTicketIdAsync(
            request.TicketId
        );
    }
}