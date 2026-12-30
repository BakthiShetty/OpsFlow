using MediatR;

namespace OpsFlow.Application.Commands.Tickets;

public class AssignTicketCommand : IRequest<bool>
{
    public int TicketId { get; set; }

    public int AssignedToUserId { get; set; }
}