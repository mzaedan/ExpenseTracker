using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Shared;

public class CreateTransactionRequest
{
    [Range(0.01, double.MaxValue)]
    public decimal Amount { get; set; }

    [Required, MaxLength(200)]
    public string Description { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Note { get; set; }

    [Required]
    public DateOnly? Date { get; set; }

    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }
}
