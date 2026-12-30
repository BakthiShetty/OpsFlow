using MediatR;
using OpsFlow.Domain.Entities;

namespace OpsFlow.Application.Queries.Tickets;

public class GetMyAssignedTicketsQuery : IRequest<IEnumerable<Ticket>>
{
    public int UserId { get; set; }
}