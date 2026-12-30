using System.ComponentModel.DataAnnotations;

namespace OpsFlow.API.Models.Requests;

public class AddTicketCommentRequest
{
    [Required]
    [StringLength(2000, MinimumLength = 1)]
    public string CommentText { get; set; } = string.Empty;
}