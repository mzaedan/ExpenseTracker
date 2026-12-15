using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Shared;

public class UpdateTransactionRequest
{
    [Range(0.01, double.MaxValue)]
    public decimal Amount { get; set; }

    [Required, MaxLength(200)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public DateOnly Date { get; set; }

    [Required]
    public int CategoryId { get; set; }
}