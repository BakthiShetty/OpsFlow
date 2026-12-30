using MediatR;

namespace OpsFlow.Application.Commands.Tickets;

public class AddTicketCommentCommand : IRequest<int>
{
    public int TicketId { get; set; }
    public int UserId { get; set; }
    public string CommentText { get; set; } = string.Empty;
}