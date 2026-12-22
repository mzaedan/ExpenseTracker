using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Shared;

public class Transaction
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue)]
    public decimal Amount { get; set; }

    [Required, MaxLength(200)]
    public string Description { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Note { get; set; }

    // Tanggal transaksi yang dipilih user (tanpa jam)
    public DateOnly Date { get; set; }

    // Kapan data diinput, selalu UTC
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int CategoryId { get; set; }

    public Category? Category { get; set; }
}