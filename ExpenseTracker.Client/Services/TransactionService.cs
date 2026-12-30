using System.Net.Http.Json;
using ExpenseTracker.Shared;

namespace ExpenseTracker.Client.Services;

public interface ITransactionService
{
    Task<List<TransactionResponse>> GetTransactionsAsync(DateOnly? from = null, DateOnly? to = null, int? categoryId = null, int page =1, int pageSize = 20);
    Task<TransactionResponse?> GetTransactionByIdAsync(int id);
    Task CreateTransactionAsync(CreateTransactionRequest request);
    Task UpdateTransactionAsync(int id, UpdateTransactionRequest request);
    Task DeleteTransactionAsync(int id);
}

public class TransactionService : ITransactionService
{
    private const string BaseUrl = "api/transactions";
    private readonly HttpClient _httpClient;

    public TransactionService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<TransactionResponse>> GetTransactionsAsync(
        DateOnly? from = null, DateOnly? to = null, int? categoryId = null, int page = 1, int pageSize = 20)
    {
        // Rangkai query string hanya dari filter yang diisi: ?from=...&to=...&categoryId=...
        var query = new List<string>();
        if (from.HasValue) query.Add($"from={from.Value:yyyy-MM-dd}");
        if (to.HasValue) query.Add($"to={to.Value:yyyy-MM-dd}");
        if (categoryId.HasValue) query.Add($"categoryId={categoryId.Value}");
        query.Add($"page={page}");
        query.Add($"pageSize={pageSize}");

        var url = $"{BaseUrl}?{string.Join("&", query)}";

        var transactions = await _httpClient.GetFromJsonAsync<List<TransactionResponse>>(url);
        return transactions ?? [];
    }

    public async Task<TransactionResponse?> GetTransactionByIdAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<TransactionResponse>($"{BaseUrl}/{id}");
    }

    public async Task CreateTransactionAsync(CreateTransactionRequest request)
    {
        var response = await _httpClient.PostAsJsonAsync(BaseUrl, request);
        await EnsureSuccessAsync(response);
    }

    public async Task UpdateTransactionAsync(int id, UpdateTransactionRequest request)
    {
        var response = await _httpClient.PutAsJsonAsync($"{BaseUrl}/{id}", request);
        await EnsureSuccessAsync(response);
    }

    public async Task DeleteTransactionAsync(int id)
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

        var errorMessage = await response.Content.ReadAsStringAsync();

        if (!string.IsNullOrWhiteSpace(errorMessage))
        {
            throw new ApplicationException(errorMessage);
        }

        throw new HttpRequestException(
            $"Request failed with status {(int)response.StatusCode}", inner: null, statusCode: response.StatusCode);
    }
}
