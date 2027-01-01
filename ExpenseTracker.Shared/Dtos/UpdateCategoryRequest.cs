using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Shared;

public class UpdateCategoryRequest
{
    [Required(ErrorMessage = "Nama kategori wajib diisi.")]
    [MaxLength(40, ErrorMessage = "Nama kategori maksimal 40 karakter.")]
    public string Name { get; set; } = string.Empty;

    [EnumDataType(typeof(CategoryType))]
    public CategoryType Type { get; set; }
}