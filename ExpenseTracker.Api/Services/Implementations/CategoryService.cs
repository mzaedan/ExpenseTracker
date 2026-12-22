using ExpenseTracker.Api.Data;
using ExpenseTracker.Api.Exceptions;
using ExpenseTracker.Api.Services.Interfaces;
using ExpenseTracker.Shared;
using Microsoft.EntityFrameworkCore;


namespace ExpenseTracker.Api.Services.Implementations;

public class CategoryService : ICategoryService
{
   private readonly AppDbContext _context;

   public CategoryService(AppDbContext context)
   {
       _context = context;
   }

   public async Task<List<CategoryResponse>> GetAllAsync(string userId)
   {
       return await _context.Categories
       .AsNoTracking()
       .Where(c => c.UserId == userId)
       .OrderBy(c => c.Name)
       .Select(c => new CategoryResponse
       {
           Id = c.Id,
           Name = c.Name,
           Type = c.Type
       })
       .ToListAsync();
   }

   public async Task<CategoryResponse?> GetCategoryByIdAsync(string userId, int id)
   {
       return await _context.Categories
       .AsNoTracking()
       .Where(c => c.Id == id && c.UserId == userId)
       .Select(c => new CategoryResponse
       {
           Id = c.Id,
           Name = c.Name,
           Type = c.Type
       })
       .FirstOrDefaultAsync(c => c.Id == id);
   }

   public async Task<CategoryResponse> CreateCategoryAsync(string userId, CreateCategoryRequest request)
   {
      var category = new Category
       {
           UserId = userId,
           Name = request.Name,
           Type = request.Type
       };

       _context.Categories.Add(category);
       await _context.SaveChangesAsync();
       return ToResponse(category);
   }

   public async Task<CategoryResponse?> UpdateCategoryAsync(string userId, int id, UpdateCategoryRequest request)
   {
       var category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

       if(category == null) return null;

       category.Name = request.Name;
       category.Type = request.Type;

       await _context.SaveChangesAsync();
       return ToResponse(category);       
   }

   public async Task<bool> DeleteCategoryAsync(string userId, int id)
   {
       var category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

       if (category == null)
       {
           return false;
       }


       if (await _context.Transactions.AnyAsync(t => t.CategoryId == id))
        {
            throw new ConflictException(
                $"Kategori '{category.Name}' masih dipakai oleh transaksi dan tidak bisa dihapus."
            );
        }

       _context.Categories.Remove(category);
       await _context.SaveChangesAsync();
       return true;
   }

   public async Task<bool> NameExistsAsync(string userId, string name, int? excludeId = null)
   {
       return await _context.Categories
       .AnyAsync(c=> c.UserId == userId && c.Name == name && (excludeId == null || c.Id != excludeId));
   }

   private static CategoryResponse ToResponse(Category c) => new()
    {
        Id = c.Id,
        Name = c.Name,
        Type = c.Type
    };

}
