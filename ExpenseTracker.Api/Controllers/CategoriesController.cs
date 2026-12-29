using ExpenseTracker.Api.Services.Interfaces;
using ExpenseTracker.Shared;
using ExpenseTracker.Api.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ExpenseTracker.Api.Controllers;
[Authorize]
[ApiController]
[Route("api/[controller]")]

public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _categoryService;

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public CategoriesController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet]
    public async Task<ActionResult<List<CategoryResponse>>> GetAll()
    {
        return Ok(await _categoryService.GetAllAsync(UserId));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CategoryResponse>> GetById(int id)
    {
        var category = await _categoryService.GetCategoryByIdAsync(UserId, id);
        if (category == null)
        {
            return NotFound();
        }
        return Ok(category);
    }

    [HttpPost]
    public async Task<ActionResult<CategoryResponse>> Create(CreateCategoryRequest request)
    {
        if (await _categoryService.NameExistsAsync(UserId, request.Name))
        {
           throw new ConflictException($"Kategori '{request.Name}' sudah ada");
        }

        var createdCategory = await _categoryService.CreateCategoryAsync(UserId, request);
        return CreatedAtAction(nameof(GetById), new { id = createdCategory.Id }, createdCategory);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<CategoryResponse>> Update(int id, UpdateCategoryRequest request)
    {
        if (await _categoryService.NameExistsAsync(UserId, request.Name, excludeId: id))
        {
            throw new ConflictException($"Kategori '{request.Name}' sudah ada");
        }

        var updatedCategory = await _categoryService.UpdateCategoryAsync(UserId, id, request);
        if (updatedCategory == null)
        {
            return NotFound();
        }
        return Ok(updatedCategory);
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id)
    {
       var deleted = await _categoryService.DeleteCategoryAsync(UserId, id);
        if (!deleted)
        {
            return NotFound();
        }
        return NoContent();
    }
}
