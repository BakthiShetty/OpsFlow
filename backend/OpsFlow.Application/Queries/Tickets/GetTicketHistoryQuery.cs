using MediatR;
using OpsFlow.Domain.Entities;

namespace OpsFlow.Application.Queries.Tickets;

public class GetTicketHistoryQuery : IRequest<IEnumerable<TicketHistory>>
{
    public int TicketId { get; set; }
}