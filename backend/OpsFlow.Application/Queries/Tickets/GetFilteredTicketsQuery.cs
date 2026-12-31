using MediatR;
using OpsFlow.Application.DTOs.Common;
using OpsFlow.Domain.Entities;

namespace OpsFlow.Application.Queries.Tickets;

public class GetFilteredTicketsQuery : IRequest<PagedResult<Ticket>>
{
    public string? Search { get; set; }
    public int? StatusId { get; set; }
    public int? PriorityId { get; set; }
    public int? CategoryId { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}