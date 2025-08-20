using Domain.Models;
using Infrastructure.DTO.ForCreateDTO;
using Infrastructure.Repositories.IRepositories;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

[Route("api/[controller]")]
[ApiController]
public class TransactionController : ControllerBase
{
    private readonly ITransactionRepository _transactionRepository;

    public TransactionController(ITransactionRepository transactionRepository)
    {
        _transactionRepository = transactionRepository;
    }

    // GET: api/Transaction
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Transaction>>> GetAll()
    {
        var transactions = await _transactionRepository.GetAllAsync(t => !t.IsDeleted);
        return Ok(transactions);
    }

    // GET: api/Transaction/account/{accountId}
    [HttpGet("account/{accountId}")]
    public async Task<ActionResult<IEnumerable<Transaction>>> GetByAccountId(Guid accountId)
    {
        var transactions = await _transactionRepository.GetByAccountIdAsync(accountId);
        return Ok(transactions);
    }

    // GET: api/Transaction/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<Transaction>> GetById(Guid id)
    {
        var transaction = await _transactionRepository.GetByIdAsync(id);
        if (transaction == null)
            return NotFound();

        return Ok(transaction);
    }

    // POST: api/Transaction
    [HttpPost]
    public async Task<ActionResult> Create([FromBody] TransactionForCreate transaction)
    {
        if (transaction == null)
            return BadRequest();

        await _transactionRepository.AddAsync(transaction);
        return Ok();
    }

    // DELETE: api/Transaction/{id}
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        await _transactionRepository.DeleteAsync(id);
        return NoContent();
    }
}
