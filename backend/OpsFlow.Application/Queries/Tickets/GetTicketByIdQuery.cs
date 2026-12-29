using MediatR;
using OpsFlow.Domain.Entities;

namespace OpsFlow.Application.Queries.Tickets;

public class GetTicketByIdQuery : IRequest<Ticket?>
{
    public int TicketId { get; set; }
}