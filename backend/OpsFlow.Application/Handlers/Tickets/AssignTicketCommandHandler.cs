using MediatR;
using OpsFlow.Application.Commands.Tickets;
using OpsFlow.Application.Interfaces.Repositories;

namespace OpsFlow.Application.Handlers.Tickets;

public class AssignTicketCommandHandler
    : IRequestHandler<AssignTicketCommand, bool>
{
    private readonly ITicketRepository _ticketRepository;
    private readonly IUserRepository _userRepository;

    public AssignTicketCommandHandler(
        ITicketRepository ticketRepository,
        IUserRepository userRepository)
    {
        _ticketRepository = ticketRepository;
        _userRepository = userRepository;
    }

    public async Task<bool> Handle(
        AssignTicketCommand request,
        CancellationToken cancellationToken)
    {
        var ticket = await _ticketRepository.GetByIdAsync(
            request.TicketId
        );

        if (ticket == null)
        {
            return false;
        }

        var engineer = await _userRepository.GetByIdAsync(
            request.AssignedToUserId
        );

        if (engineer == null || !engineer.IsActive)
        {
            throw new InvalidOperationException(
                "The selected engineer does not exist or is inactive."
            );
        }

        var roles = await _userRepository.GetUserRolesAsync(
            request.AssignedToUserId
        );

        if (!roles.Any(role => role.RoleName == "SupportEngineer"))
        {
            throw new InvalidOperationException(
                "The selected user is not a Support Engineer."
            );
        }

        ticket.AssignedToUserId = request.AssignedToUserId;

        var assignedStatusId =
            await _ticketRepository.GetStatusIdByNameAsync("Assigned");

        if (assignedStatusId == null)
        {
            throw new InvalidOperationException(
                "Assigned ticket status was not found."
            );
        }

        ticket.StatusId = assignedStatusId.Value;
        ticket.UpdatedAt = DateTime.UtcNow;

        return await _ticketRepository.UpdateAssignmentAsync(ticket);
    }
}