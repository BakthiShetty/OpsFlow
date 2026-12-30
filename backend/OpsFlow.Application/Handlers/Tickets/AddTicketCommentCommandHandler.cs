using MediatR;
using OpsFlow.Application.Commands.Tickets;
using OpsFlow.Application.Interfaces.Repositories;
using OpsFlow.Domain.Entities;
namespace OpsFlow.Application.Handlers.Tickets;

public class AddTicketCommentCommandHandler
    : IRequestHandler<AddTicketCommentCommand, int>
{
    private readonly ITicketRepository _ticketRepository;

    public AddTicketCommentCommandHandler(
    ITicketRepository ticketRepository)
    {
        _ticketRepository = ticketRepository;
    }

    public async Task<int> Handle(
        AddTicketCommentCommand request,
        CancellationToken cancellationToken)
    {
        var comment = new TicketComment
        {
            TicketId = request.TicketId,
            UserId = request.UserId,
            CommentText = request.CommentText,
            CreatedAt = DateTime.UtcNow
        };

        return await _ticketRepository.AddCommentAsync(comment);
    }
}