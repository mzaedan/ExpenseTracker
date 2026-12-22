using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Shared;

public class Category
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public CategoryType Type { get; set; }
}