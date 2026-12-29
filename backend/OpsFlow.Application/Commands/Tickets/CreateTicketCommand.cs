using MediatR;

namespace OpsFlow.Application.Commands.Tickets;

public class CreateTicketCommand : IRequest<int>
{
    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public int CreatedByUserId { get; set; }

    public int CategoryId { get; set; }

    public int PriorityId { get; set; }
}