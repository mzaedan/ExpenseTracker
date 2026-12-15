using ExpenseTracker.Api.Services.Interfaces;
using ExpenseTracker.Shared;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]

public class TransactionsController : ControllerBase
{
    private readonly ITransactionService _transactionService;

    public TransactionsController(ITransactionService transactionService)
    {
        _transactionService = transactionService;
    }

    [HttpGet]
    public async Task<ActionResult<List<TransactionResponse>>> GetAll
    ([FromQuery] DateOnly? from, 
    [FromQuery] DateOnly? to, 
    [FromQuery] int? categoryId)

    {
        if (from.HasValue && to.HasValue && from.Value > to.Value)
        {
            return BadRequest("The 'from' date cannot be later than the 'to' date.");
        }

        return Ok(await _transactionService.GetAllAsync(from, to, categoryId));
    }


    [HttpGet("{id}")]
    public async Task<ActionResult<TransactionResponse>> GetTransactionById(int id)
    {
       var transaction = await _transactionService.GetTransactionByIdAsync(id);
        if (transaction == null)
        {
            return NotFound();
        }
        return Ok(transaction);
    }

    [HttpPost]
    public async Task<ActionResult<TransactionResponse>> CreateTransaction(CreateTransactionRequest transactionRequest)
    {
        if (!await _transactionService.CategoryExistsAsync(transactionRequest.CategoryId))
        {
            return BadRequest($"Category with ID {transactionRequest.CategoryId} does not exist.");
        }

        var createdTransaction = await _transactionService.CreateTransactionAsync(transactionRequest);
        return CreatedAtAction(nameof(GetTransactionById), new { id = createdTransaction.Id }, createdTransaction);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<TransactionResponse>> UpdateTransaction(int id, UpdateTransactionRequest transactionRequest)
    {
        if (!await _transactionService.CategoryExistsAsync(transactionRequest.CategoryId))
        {
            return BadRequest($"Category with ID {transactionRequest.CategoryId} does not exist.");
        }

        var updatedTransaction = await _transactionService.UpdateTransactionAsync(id, transactionRequest);
        if (updatedTransaction == null)
        {
            return NotFound();
        }

        return Ok(updatedTransaction);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTransaction(int id)
    {
        var deleted = await _transactionService.DeleteTransactionAsync(id);
        if (!deleted)
        {
            return NotFound();
        }
        return NoContent();
    }
}