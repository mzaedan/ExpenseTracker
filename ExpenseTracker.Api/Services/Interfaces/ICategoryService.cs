using ExpenseTracker.Shared;

namespace ExpenseTracker.Api.Services.Interfaces;

public interface ICategoryService
{
    Task<List<CategoryResponse>> GetAllAsync();

    Task<CategoryResponse?> GetCategoryByIdAsync(int id);

    Task<CategoryResponse> CreateCategoryAsync(CreateCategoryRequest categoryRequest);

    Task<CategoryResponse?> UpdateCategoryAsync(int id, UpdateCategoryRequest categoryRequest);

    Task<bool> DeleteCategoryAsync(int id);

    Task<bool> NameExistsAsync(string name, int? excludeId = null);
}
