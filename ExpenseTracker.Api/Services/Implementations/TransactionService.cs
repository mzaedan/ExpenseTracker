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

    public async Task<List<TransactionResponse>> GetAllAsync(string userId, DateOnly? from, DateOnly? to, int? categoryId, string? search, int page, int pageSize)
    {
        var query = _context.Transactions
        .AsNoTracking()
        .Include(t => t.Category)
        .Where(t => t.UserId == userId)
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

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{search.Trim()}%";
            query = query.Where(t => EF.Functions.ILike(t.Description, pattern));
        }

        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var transactions = await query
            .OrderByDescending(t => t.Date)
            .ThenByDescending(t => t.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return transactions.Select(ToResponse).ToList();
    }

    public async Task<TransactionResponse?> GetTransactionByIdAsync(string userId, int id)
    {
        var transaction = await _context.Transactions
            .AsNoTracking()
            .Include(t => t.Category)
            .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

        return transaction == null ? null : ToResponse(transaction);
    }

    public async Task<TransactionResponse> CreateTransactionAsync(string userId, CreateTransactionRequest transactionRequest)
    {
        await EnsureCategoryExistAsync(userId, transactionRequest.CategoryId);

        var transaction = new Transaction
        {
            UserId = userId,
            Amount = transactionRequest.Amount,
            Date = transactionRequest.Date!.Value,
            CategoryId = transactionRequest.CategoryId,
            Description = transactionRequest.Description,
            Note = transactionRequest.Note
        };

        _context.Transactions.Add(transaction);
        await _context.SaveChangesAsync();

        await _context.Entry(transaction).Reference(t => t.Category).LoadAsync();

        return ToResponse(transaction);
    }

    public async Task<TransactionResponse?> UpdateTransactionAsync(string userId, int id, UpdateTransactionRequest request)
    {
       var transaction = await _context.Transactions
       .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

        if (transaction == null)
        {
            return null;
        }
        
        await EnsureCategoryExistAsync(userId, request.CategoryId);

        transaction.Amount = request.Amount;
        transaction.Date = request.Date!.Value;
        transaction.CategoryId = request.CategoryId;
        transaction.Description = request.Description;
        transaction.Note = request.Note;

        await _context.SaveChangesAsync();

        await _context.Entry(transaction).Reference(t => t.Category).LoadAsync();

        return ToResponse(transaction);
    }

    public async Task<bool> DeleteTransactionAsync(string userId, int id)
    {
        var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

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

    private async Task EnsureCategoryExistAsync(string userId, int categoryId)
    {
        var exist = await _context.Categories.AnyAsync(c => c.Id == categoryId && c.UserId == userId);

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

    public async Task<int> CountAsync(string userId)
    {
        return await _context.Transactions.CountAsync(t => t.UserId == userId);
    }
    

}