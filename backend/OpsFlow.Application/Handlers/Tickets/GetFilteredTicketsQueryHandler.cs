using MediatR;
using OpsFlow.Application.DTOs.Common;
using OpsFlow.Application.Interfaces.Repositories;
using OpsFlow.Application.Queries.Tickets;
using OpsFlow.Domain.Entities;

namespace OpsFlow.Application.Handlers.Tickets;

public class GetFilteredTicketsQueryHandler
    : IRequestHandler<GetFilteredTicketsQuery, PagedResult<Ticket>>
{
    private readonly ITicketRepository _ticketRepository;

    public GetFilteredTicketsQueryHandler(
        ITicketRepository ticketRepository)
    {
        _ticketRepository = ticketRepository;
    }

    public async Task<PagedResult<Ticket>> Handle(
        GetFilteredTicketsQuery request,
        CancellationToken cancellationToken)
    {
        return await _ticketRepository.GetFilteredAsync(
            request.Search,
            request.StatusId,
            request.PriorityId,
            request.CategoryId,
            request.PageNumber,
            request.PageSize
        );
    }
}