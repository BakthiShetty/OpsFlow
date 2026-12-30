using MediatR;
using OpsFlow.Application.Commands.Tickets;
using OpsFlow.Application.Interfaces.Repositories;

namespace OpsFlow.Application.Handlers.Tickets;

public class UpdateTicketCommandHandler
    : IRequestHandler<UpdateTicketCommand, bool>
{
    private readonly ITicketRepository _ticketRepository;

    public UpdateTicketCommandHandler(
        ITicketRepository ticketRepository)
    {
        _ticketRepository = ticketRepository;
    }

    public async Task<bool> Handle(
        UpdateTicketCommand request,
        CancellationToken cancellationToken)
    {
        var ticket = await _ticketRepository.GetByIdAsync(
            request.TicketId
        );

        if (ticket == null)
        {
            return false;
        }

        ticket.Title = request.Title.Trim();
        ticket.Description = request.Description.Trim();
        ticket.CategoryId = request.CategoryId;
        ticket.PriorityId = request.PriorityId;
        ticket.UpdatedAt = DateTime.UtcNow;

        return await _ticketRepository.UpdateAsync(ticket);
    }
}