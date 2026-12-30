using MediatR;
using OpsFlow.Application.Commands.Tickets;
using OpsFlow.Application.Interfaces.Repositories;
using OpsFlow.Domain.Entities;

namespace OpsFlow.Application.Handlers.Tickets;

public class UpdateTicketStatusCommandHandler
    : IRequestHandler<UpdateTicketStatusCommand, bool>
{
    private readonly ITicketRepository _ticketRepository;
    private readonly ITicketHistoryRepository _historyRepository;

    public UpdateTicketStatusCommandHandler(
        ITicketRepository ticketRepository,
        ITicketHistoryRepository historyRepository)
    {
        _ticketRepository = ticketRepository;
        _historyRepository = historyRepository;
    }

    public async Task<bool> Handle(
        UpdateTicketStatusCommand request,
        CancellationToken cancellationToken)
    {
        var ticket = await _ticketRepository.GetByIdAsync(
            request.TicketId
        );

        if (ticket == null)
            return false;

        var oldStatus = await _ticketRepository
            .GetStatusNameByIdAsync(ticket.StatusId);

        var newStatus = await _ticketRepository
            .GetStatusNameByIdAsync(request.StatusId);

        if (newStatus == null)
        {
            throw new InvalidOperationException(
                "The selected ticket status does not exist."
            );
        }

        ticket.StatusId = request.StatusId;
        ticket.UpdatedAt = DateTime.UtcNow;

        if (newStatus == "Resolved")
        {
            ticket.ResolvedAt = DateTime.UtcNow;
        }

        var updated = await _ticketRepository.UpdateStatusAsync(ticket);

        if (!updated)
            return false;

        var history = new TicketHistory
        {
            TicketId = request.TicketId,
            ChangedByUserId = request.ChangedByUserId,
            FieldChanged = "Status",
            OldValue = oldStatus,
            NewValue = newStatus,
            ChangedAt = DateTime.UtcNow
        };

        await _historyRepository.AddAsync(history);

        return true;
    }
}