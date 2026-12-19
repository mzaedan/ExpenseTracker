using ExpenseTracker.Api.Data;
using ExpenseTracker.Api.Exceptions;
using ExpenseTracker.Api.Services.Interfaces;
using ExpenseTracker.Shared;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Api.Services.Implementations;

public class TransactionService : ITransactionService
{
    private readonly AppDbContext _context;

    public TransactionService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<TransactionResponse>> GetAllAsync(DateOnly? from, DateOnly? to, int? categoryId)
    {
        var query = _context.Transactions
        .AsNoTracking()
        .Include(t => t.Category)
        .AsQueryable();

        if (from.HasValue)
        {
            query = query.Where(t => t.Date >= from.Value);
        }

        if (to.HasValue)
        {
            query = query.Where(t => t.Date <= to.Value);
        }

        if (categoryId.HasValue)
        {
            query = query.Where(t => t.CategoryId == categoryId.Value);
        }

        var transactions = await query
            .OrderByDescending(t => t.Date)
            .ThenByDescending(t => t.Id)
            .ToListAsync();

        return transactions.Select(ToResponse).ToList();
    }

    public async Task<TransactionResponse?> GetTransactionByIdAsync(int id)
    {
        var transaction = await _context.Transactions
            .AsNoTracking()
            .Include(t => t.Category)
            .FirstOrDefaultAsync(t => t.Id == id);

        return transaction == null ? null : ToResponse(transaction);
    }

    public async Task<TransactionResponse> CreateTransactionAsync(CreateTransactionRequest transactionRequest)
    {
        await EnsureCategoryExistAsync(transactionRequest.CategoryId);

        var transaction = new Transaction
        {
            Amount = transactionRequest.Amount,
            Date = transactionRequest.Date,
            CategoryId = transactionRequest.CategoryId,
            Description = transactionRequest.Description,
            Note = transactionRequest.Note
        };

        _context.Transactions.Add(transaction);
        await _context.SaveChangesAsync();

        await _context.Entry(transaction).Reference(t => t.Category).LoadAsync();

        return ToResponse(transaction);
    }

    public async Task<TransactionResponse?> UpdateTransactionAsync(int id, UpdateTransactionRequest request)
    {
        var transaction = await _context.Transactions.FindAsync(id);

        if (transaction == null)
        {
            return null;
        }
        
        await EnsureCategoryExistAsync(request.CategoryId);

        transaction.Amount = request.Amount;
        transaction.Date = request.Date;
        transaction.CategoryId = request.CategoryId;
        transaction.Description = request.Description;
        transaction.Note = request.Note;

        await _context.SaveChangesAsync();

        await _context.Entry(transaction).Reference(t => t.Category).LoadAsync();

        return ToResponse(transaction);
    }

    public async Task<bool> DeleteTransactionAsync(int id)
    {
        var transaction = await _context.Transactions.FindAsync(id);

        if (transaction == null)
        {
            return false;
        }

        _context.Transactions.Remove(transaction);
        await _context.SaveChangesAsync();

        return true;
    }

    // public async Task<bool> CategoryExistsAsync(int categoryId)
    // {
    //     return await _context.Categories.AnyAsync(c => c.Id == categoryId);
    // }

    private async Task EnsureCategoryExistAsync(int categoryId)
    {
        var exist = await _context.Categories.AnyAsync(c => c.Id == categoryId);

        if(!exist)
        {
            throw new BadRequestException($"Category with ID {categoryId} does not exist");
        }
    }

    private static TransactionResponse ToResponse(Transaction transaction)
    {
        return new TransactionResponse
        {
            Id = transaction.Id,
            Amount = transaction.Amount,
            Description = transaction.Description,
            Date = transaction.Date,
            CreatedAt = transaction.CreatedAt,
            CategoryId = transaction.CategoryId,
            CategoryName = transaction.Category?.Name ?? string.Empty,
            CategoryType = transaction.Category?.Type.ToString() ?? string.Empty,
            Note = transaction.Note
        };
    }

    public async Task<int> CountAsync()
    {
        return await _context.Transactions.CountAsync();
    }
    

}