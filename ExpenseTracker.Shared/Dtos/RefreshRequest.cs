using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Shared;

public class RefreshRequest
{
    [Required]
    public string RefreshToken { get; set; } = string.Empty;
}