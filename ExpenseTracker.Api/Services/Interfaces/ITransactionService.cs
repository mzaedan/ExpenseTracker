using ExpenseTracker.Shared;

namespace ExpenseTracker.Api.Services.Interfaces;

public interface ITransactionService
{
   Task<List<TransactionResponse>> GetAllAsync(string userId, DateOnly? from, DateOnly? to, int? categoryId, string? search, int page, int pageSize);

   Task<TransactionResponse?> GetTransactionByIdAsync(string userId, int id);

   Task<TransactionResponse> CreateTransactionAsync(string userId, CreateTransactionRequest  transactionRequest);

   Task<TransactionResponse?> UpdateTransactionAsync(string userId,int id, UpdateTransactionRequest transactionRequest);

    Task<bool> DeleteTransactionAsync(string userId, int id);
    
    // Task<bool> CategoryExistsAsync(int categoryId);
    Task<int> CountAsync(string userId);
}