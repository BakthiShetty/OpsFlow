using MediatR;

namespace OpsFlow.Application.Commands.Tickets;

public class UpdateTicketStatusCommand : IRequest<bool>
{
    public int TicketId { get; set; }
    public int StatusId { get; set; }

    public int ChangedByUserId { get; set; }
}