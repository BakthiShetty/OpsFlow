namespace OpsFlow.Domain.Entities;

public class Ticket
{
    public int TicketId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public int CreatedByUserId { get; set; }

    public int? AssignedToUserId { get; set; }

    public int CategoryId { get; set; }

    public int PriorityId { get; set; }

    public int StatusId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public DateTime? ResolvedAt { get; set; }

    public string? CreatedByName { get; set; }

public string? AssignedToName { get; set; }
}