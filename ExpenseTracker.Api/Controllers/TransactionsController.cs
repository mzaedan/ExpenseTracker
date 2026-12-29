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

public class TransactionsController : ControllerBase
{
    private readonly ITransactionService _transactionService;

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public TransactionsController(ITransactionService transactionService)
    {
        _transactionService = transactionService;
    }

    [HttpGet]
    public async Task<ActionResult<List<TransactionResponse>>> GetAll
    ([FromQuery] DateOnly? from, 
    [FromQuery] DateOnly? to, 
    [FromQuery] int? categoryId,
    [FromQuery] string? search,
    [FromQuery] int page = 1,
    [FromQuery] int pageSize = 20)
    

    {
        if (from.HasValue && to.HasValue && from.Value > to.Value)
        {
            throw new BadRequestException("Tanggal 'From' tidak boleh setelah to");
        }

        return Ok(await _transactionService.GetAllAsync(UserId, from, to, categoryId, search, page, pageSize));
    }


    [HttpGet("{id}")]
    public async Task<ActionResult<TransactionResponse>> GetTransactionById(int id)
    {
       var transaction = await _transactionService.GetTransactionByIdAsync(UserId, id);
        if (transaction == null)
        {
            return NotFound();
        }
        return Ok(transaction);
    }

    [HttpPost]
    public async Task<ActionResult<TransactionResponse>> CreateTransaction(CreateTransactionRequest transactionRequest)
    {
        var createdTransaction = await _transactionService.CreateTransactionAsync(UserId, transactionRequest);
        return CreatedAtAction(nameof(GetTransactionById), new { id = createdTransaction.Id }, createdTransaction);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<TransactionResponse>> UpdateTransaction(int id, UpdateTransactionRequest transactionRequest)
    {

        var updatedTransaction = await _transactionService.UpdateTransactionAsync(UserId, id, transactionRequest);
        if (updatedTransaction == null)
        {
            return NotFound();
        }

        return Ok(updatedTransaction);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTransaction(int id)
    {
        var deleted = await _transactionService.DeleteTransactionAsync(UserId, id);
        if (!deleted)
        {
            return NotFound();
        }
        return NoContent();
    }

    [HttpGet("count")]
    public async Task<ActionResult<int>>GetCount()
    {
        return Ok(await _transactionService.CountAsync(UserId));
    }
}