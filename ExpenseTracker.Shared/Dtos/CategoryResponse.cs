using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Shared;

public class CategoryResponse
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public CategoryType Type { get; set; }
    
}