using System.ComponentModel.DataAnnotations;

namespace OpsFlow.API.Models.Requests;

public class UpdateUserRequest
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    public bool IsActive { get; set; }
}