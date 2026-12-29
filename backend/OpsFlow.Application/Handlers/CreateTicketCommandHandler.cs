using MediatR;
using OpsFlow.Application.Commands.Tickets;
using OpsFlow.Application.Interfaces.Repositories;
using OpsFlow.Domain.Entities;

namespace OpsFlow.Application.Handlers.Tickets;

public class CreateTicketCommandHandler
    : IRequestHandler<CreateTicketCommand, int>
{
    private readonly ITicketRepository _ticketRepository;

    public CreateTicketCommandHandler(
        ITicketRepository ticketRepository)
    {
        _ticketRepository = ticketRepository;
    }

    public async Task<int> Handle(
        CreateTicketCommand request,
        CancellationToken cancellationToken)
    {
        // Get the Open status ID from the database
        var openStatusId =
            await _ticketRepository.GetStatusIdByNameAsync("Open");

        if (openStatusId == null)
        {
            throw new InvalidOperationException(
                "Open ticket status was not found."
            );
        }

        // Create the ticket entity
        var ticket = new Ticket
        {
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),

            CreatedByUserId = request.CreatedByUserId,

            AssignedToUserId = null,

            CategoryId = request.CategoryId,
            PriorityId = request.PriorityId,

            StatusId = openStatusId.Value,

            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,

            ResolvedAt = null
        };

        // Save the ticket
        var ticketId =
            await _ticketRepository.CreateAsync(ticket);

        return ticketId;
    }
}