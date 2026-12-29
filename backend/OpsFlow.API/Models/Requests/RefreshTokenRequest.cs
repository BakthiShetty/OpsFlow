using System.ComponentModel.DataAnnotations;

namespace OpsFlow.API.Models.Requests;

public class RefreshTokenRequest
{
    [Required]
    public string RefreshToken { get; set; } = string.Empty;
}