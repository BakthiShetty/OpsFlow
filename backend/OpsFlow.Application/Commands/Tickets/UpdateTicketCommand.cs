using MediatR;

namespace OpsFlow.Application.Commands.Tickets;

public class UpdateTicketCommand : IRequest<bool>
{
    public int TicketId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public int PriorityId { get; set; }
}