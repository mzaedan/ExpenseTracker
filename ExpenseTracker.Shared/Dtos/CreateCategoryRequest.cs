using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Shared;

public class CreateCategoryRequest
{
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [EnumDataType(typeof(CategoryType))]
    public CategoryType Type { get; set; }

}
