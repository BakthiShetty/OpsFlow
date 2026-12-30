using System.ComponentModel.DataAnnotations;

namespace OpsFlow.API.Models.Requests;

public class UpdateTicketStatusRequest
{
    [Range(1, int.MaxValue)]
    public int StatusId { get; set; }
}