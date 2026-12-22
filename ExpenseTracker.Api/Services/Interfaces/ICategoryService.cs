using ExpenseTracker.Shared;

namespace ExpenseTracker.Api.Services.Interfaces;

public interface ICategoryService
{
    Task<List<CategoryResponse>> GetAllAsync(string userId);

    Task<CategoryResponse?> GetCategoryByIdAsync(string userId, int id);

    Task<CategoryResponse> CreateCategoryAsync(string userId, CreateCategoryRequest categoryRequest);

    Task<CategoryResponse?> UpdateCategoryAsync(string userId, int id, UpdateCategoryRequest categoryRequest);

    Task<bool> DeleteCategoryAsync(string userId, int id);

    Task<bool> NameExistsAsync(string userId, string name, int? excludeId = null);
}
