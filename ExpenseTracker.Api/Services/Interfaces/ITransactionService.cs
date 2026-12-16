using ExpenseTracker.Shared;

namespace ExpenseTracker.Api.Services.Interfaces;

public interface ITransactionService
{
   Task<List<TransactionResponse>> GetAllAsync(DateOnly? from, DateOnly? to, int? categoryId);

   Task<TransactionResponse?> GetTransactionByIdAsync(int id);

   Task<TransactionResponse> CreateTransactionAsync(CreateTransactionRequest  transactionRequest);

   Task<TransactionResponse?> UpdateTransactionAsync(int id, UpdateTransactionRequest transactionRequest);

    Task<bool> DeleteTransactionAsync(int id);
    
    // Task<bool> CategoryExistsAsync(int categoryId);
    Task<int> CountAsync();
}