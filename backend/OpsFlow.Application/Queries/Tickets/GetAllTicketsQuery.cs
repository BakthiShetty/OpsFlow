using MediatR;
using OpsFlow.Domain.Entities;

namespace OpsFlow.Application.Queries.Tickets;

public class GetAllTicketsQuery : IRequest<IEnumerable<Ticket>>
{
}