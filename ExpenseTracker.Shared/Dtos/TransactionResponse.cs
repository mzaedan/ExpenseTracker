using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Shared;

public class TransactionResponse
{
    public int Id { get; set; }

    public decimal Amount { get; set; }

    public string Description { get; set; } = string.Empty;

    public string? Note { get; set; }
    
    public DateOnly Date { get; set; }

    public DateTime CreatedAt { get; set; }

    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = string.Empty;

    public string CategoryType { get; set; } = string.Empty;

}
