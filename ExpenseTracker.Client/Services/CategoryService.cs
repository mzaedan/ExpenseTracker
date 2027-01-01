using System.Net.Http.Json;
using ExpenseTracker.Shared;
using System.Net;

namespace ExpenseTracker.Client.Services;

public interface ICategoryService
{
    Task<List<CategoryResponse>> GetCategoriesAsync();
    Task<CategoryResponse?> GetCategoryByIdAsync(int id);
    Task CreateCategoryAsync(CreateCategoryRequest category);
    Task UpdateCategoryAsync(int id, UpdateCategoryRequest category);
    Task DeleteCategoryAsync(int id);
    
}

public class CategoryService : ICategoryService
{
    private const string BaseUrl = "api/categories";
    private readonly HttpClient _httpClient;
    private record ApiProblem(string? Detail);

    public CategoryService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<CategoryResponse>> GetCategoriesAsync()
    {
        var categories = await _httpClient.GetFromJsonAsync<List<CategoryResponse>>(BaseUrl);
        return categories ?? [];
    }

    public async Task<CategoryResponse?> GetCategoryByIdAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<CategoryResponse>($"{BaseUrl}/{id}");
    }

    public async Task CreateCategoryAsync(CreateCategoryRequest request)
    {
        var response = await _httpClient.PostAsJsonAsync(BaseUrl, request);
        await EnsureSuccessAsync(response);
    }

    public async Task UpdateCategoryAsync(int id, UpdateCategoryRequest request)
    {
        var response = await _httpClient.PutAsJsonAsync($"{BaseUrl}/{id}", request);
        await EnsureSuccessAsync(response);
    }

    public async Task DeleteCategoryAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"{BaseUrl}/{id}");
        await EnsureSuccessAsync(response);
    }


    private static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
        {
           return;
        }
        
        if (response.StatusCode == HttpStatusCode.Conflict)
        {
            var problem = await response.Content.ReadFromJsonAsync<ApiProblem>();
            throw new HttpRequestException(
                problem?.Detail ?? "Permintaan tidak dapat diproses.",
                inner: null,
                statusCode: response.StatusCode);
        }

        var errorMassage = await response.Content.ReadAsStringAsync();

        if (!string.IsNullOrWhiteSpace(errorMassage))
        {
            throw new ApplicationException(errorMassage);
        }

        throw new HttpRequestException(errorMassage, inner: null, statusCode: response.StatusCode);
    }
}