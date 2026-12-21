using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Contracts;

namespace ExpenseTracker.Shared;

public class LoginRequest
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}