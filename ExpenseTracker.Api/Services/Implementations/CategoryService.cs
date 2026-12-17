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

   public async Task<List<CategoryResponse>> GetAllAsync()
   {
       return await _context.Categories
       .AsNoTracking()
       .OrderBy(c => c.Name)
       .Select(c => new CategoryResponse
       {
           Id = c.Id,
           Name = c.Name,
           Type = c.Type
       })
       .ToListAsync();
   }

   public async Task<CategoryResponse?> GetCategoryByIdAsync(int id)
   {
       return await _context.Categories
       .AsNoTracking()
       .Where(c => c.Id == id)
       .Select(c => new CategoryResponse
       {
           Id = c.Id,
           Name = c.Name,
           Type = c.Type
       })
       .FirstOrDefaultAsync(c => c.Id == id);
   }

   public async Task<CategoryResponse> CreateCategoryAsync(CreateCategoryRequest request)
   {
      var category = new Category
      {
           Name = request.Name,
           Type = request.Type
       };

       _context.Categories.Add(category);
       await _context.SaveChangesAsync();
       return ToResponse(category);
   }

   public async Task<CategoryResponse?> UpdateCategoryAsync(int id, UpdateCategoryRequest request)
   {
       var category = await _context.Categories.FindAsync(id);
       if (category == null)
       {
           return null;
       }

       category.Name = request.Name;
       category.Type = request.Type;

       await _context.SaveChangesAsync();
       return ToResponse(category);
   }

   public async Task<bool> DeleteCategoryAsync(int id)
   {
       var category = await _context.Categories.FindAsync(id);
       if (category == null)
       {
           return false;
       }

       var isUsed = await _context.Transactions.AnyAsync(t => t.CategoryId == id);

       if (isUsed)
        {
            throw new ConflictException(
                $"Kategori '{category.Name}' masih dipakai oleh transaksi dan tidak bisa dihapus."
            );
        }

       _context.Categories.Remove(category);
       await _context.SaveChangesAsync();
       return true;
   }

   public async Task<bool> NameExistsAsync(string name, int? excludeId = null)
   {
       return await _context.Categories
       .AnyAsync(c => c.Name == name && (excludeId == null || c.Id != excludeId));
   }

   private static CategoryResponse ToResponse(Category c) => new()
    {
        Id = c.Id,
        Name = c.Name,
        Type = c.Type
    };

}
