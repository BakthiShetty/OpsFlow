using MediatR;
using OpsFlow.Application.Commands.Tickets;
using OpsFlow.Application.Interfaces.Repositories;

namespace OpsFlow.Application.Handlers.Tickets;

public class UpdateTicketStatusCommandHandler
    : IRequestHandler<UpdateTicketStatusCommand, bool>
{
    private readonly ITicketRepository _ticketRepository;

    public UpdateTicketStatusCommandHandler(
        ITicketRepository ticketRepository)
    {
        _ticketRepository = ticketRepository;
    }

    public async Task<bool> Handle(
        UpdateTicketStatusCommand request,
        CancellationToken cancellationToken)
    {
        var ticket = await _ticketRepository.GetByIdAsync(
            request.TicketId
        );

        if (ticket == null)
        {
            return false;
        }

        var statusExists = await _ticketRepository
            .GetStatusNameByIdAsync(request.StatusId);

        if (statusExists == null)
        {
            throw new InvalidOperationException(
                "The selected ticket status does not exist."
            );
        }

        ticket.StatusId = request.StatusId;
        ticket.UpdatedAt = DateTime.UtcNow;

        if (statusExists == "Resolved")
        {
            ticket.ResolvedAt = DateTime.UtcNow;
        }

        return await _ticketRepository.UpdateStatusAsync(ticket);
    }
}