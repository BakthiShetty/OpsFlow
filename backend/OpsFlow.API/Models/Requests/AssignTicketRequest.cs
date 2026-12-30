using System.ComponentModel.DataAnnotations;

namespace OpsFlow.API.Models.Requests;

public class AssignTicketRequest
{
    [Range(1, int.MaxValue)]
    public int AssignedToUserId { get; set; }
}