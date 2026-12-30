using MediatR;
using Microsoft.AspNetCore.Mvc;
using OpsFlow.API.Models.Requests;
using OpsFlow.Application.Commands.Tickets;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using OpsFlow.Application.Queries.Tickets;
namespace OpsFlow.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class TicketsController : ControllerBase
{
    private readonly IMediator _mediator;

    public TicketsController(IMediator mediator)
    {
        _mediator = mediator;
    }

   [HttpPost]
public async Task<IActionResult> CreateTicket(
    [FromBody] CreateTicketRequest request)
{
    var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

    if (userIdClaim == null)
    {
        return Unauthorized();
    }

    var userId = int.Parse(userIdClaim.Value);

    var command = new CreateTicketCommand
    {
        Title = request.Title,
        Description = request.Description,
        CreatedByUserId = userId,
        CategoryId = request.CategoryId,
        PriorityId = request.PriorityId
    };

    var ticketId = await _mediator.Send(command);

    return Created(
        $"/api/tickets/{ticketId}",
        new
        {
            ticketId,
            message = "Ticket created successfully."
        });
}

[HttpGet("{id:int}")]
public async Task<IActionResult> GetTicketById(int id)
{
    var ticket = await _mediator.Send(
        new GetTicketByIdQuery
        {
            TicketId = id
        });

    if (ticket == null)
    {
        return NotFound(new
        {
            message = "Ticket not found."
        });
    }

    return Ok(ticket);
}

[HttpGet]
public async Task<IActionResult> GetAllTickets(
    [FromQuery] string? search,
    [FromQuery] int? statusId,
    [FromQuery] int? priorityId,
    [FromQuery] int? categoryId,
    [FromQuery] int pageNumber = 1,
    [FromQuery] int pageSize = 10)
{
    var query = new GetFilteredTicketsQuery
    {
        Search = search,
        StatusId = statusId,
        PriorityId = priorityId,
        CategoryId = categoryId,
        PageNumber = pageNumber,
        PageSize = pageSize
    };

    var tickets = await _mediator.Send(query);

    return Ok(tickets);
}

[HttpPut("{id:int}")]
public async Task<IActionResult> UpdateTicket(
    int id,
    [FromBody] UpdateTicketRequest request)
{
    var command = new UpdateTicketCommand
    {
        TicketId = id,
        Title = request.Title,
        Description = request.Description,
        CategoryId = request.CategoryId,
        PriorityId = request.PriorityId
    };

    var result = await _mediator.Send(command);

    if (!result)
    {
        return NotFound(new
        {
            message = "Ticket not found."
        });
    }

    return Ok(new
    {
        message = "Ticket updated successfully."
    });
}

[HttpPut("{id:int}/assign")]
[Authorize(Roles = "SupportManager,Admin")]
public async Task<IActionResult> AssignTicket(
    int id,
    [FromBody] AssignTicketRequest request)
{
    var command = new AssignTicketCommand
    {
        TicketId = id,
        AssignedToUserId = request.AssignedToUserId
    };

    var result = await _mediator.Send(command);

    if (!result)
    {
        return NotFound(new
        {
            message = "Ticket not found."
        });
    }

    return Ok(new
    {
        message = "Ticket assigned successfully."
    });
}
[HttpGet("my-assigned")]
[Authorize(Roles = "SupportEngineer")]
public async Task<IActionResult> GetMyAssignedTickets()
{
    var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

    if (userIdClaim == null)
    {
        return Unauthorized();
    }

    var userId = int.Parse(userIdClaim.Value);

    var tickets = await _mediator.Send(
        new GetMyAssignedTicketsQuery
        {
            UserId = userId
        });

    return Ok(tickets);
}
    [HttpPut("{id:int}/status")]
[Authorize(Roles = "SupportEngineer,SupportManager,Admin")]
public async Task<IActionResult> UpdateTicketStatus(
    int id,
    [FromBody] UpdateTicketStatusRequest request)
{
    var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

    if (userIdClaim == null)
        return Unauthorized();

    var command = new UpdateTicketStatusCommand
    {
        TicketId = id,
        StatusId = request.StatusId,
        ChangedByUserId = int.Parse(userIdClaim.Value)
    };

    var result = await _mediator.Send(command);

    if (!result)
        return NotFound(new { message = "Ticket not found." });

    return Ok(new { message = "Ticket status updated successfully." });
}
[HttpPost("{id:int}/comments")]
public async Task<IActionResult> AddComment(
    int id,
    [FromBody] AddTicketCommentRequest request)
{
    var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

    if (userIdClaim == null)
        return Unauthorized();

    var command = new AddTicketCommentCommand
    {
        TicketId = id,
        UserId = int.Parse(userIdClaim.Value),
        CommentText = request.CommentText
    };

    var commentId = await _mediator.Send(command);

    return Ok(new
    {
        CommentId = commentId,
        Message = "Comment added successfully."
    });
}
[HttpGet("{id:int}/comments")]
public async Task<IActionResult> GetTicketComments(int id)
{
    var comments = await _mediator.Send(
        new GetTicketCommentsQuery
        {
            TicketId = id
        }
    );

    return Ok(comments);
}

[HttpGet("{id:int}/history")]
public async Task<IActionResult> GetTicketHistory(int id)
{
    var history = await _mediator.Send(
        new GetTicketHistoryQuery { TicketId = id }
    );

    return Ok(history);
}
}