using MediatR;
using OpsFlow.Domain.Entities;

namespace OpsFlow.Application.Queries.Tickets;

public class GetTicketCommentsQuery : IRequest<IEnumerable<TicketComment>>
{
    public int TicketId { get; set; }
}