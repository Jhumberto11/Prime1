using API_PRIMECRM.Domain.DTOs.Finance;
using API_PRIMECRM.Domain.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace API_PRIMECRM.Controllers.Finances
{
    [ApiController]
    [Route("api/transactions")]
    public class TransactionsController : ControllerBase
    {
        private readonly ITransactionsService _transactionsService;

        public TransactionsController(
            ITransactionsService transactionsService)
        {
            _transactionsService = transactionsService
                ?? throw new ArgumentNullException(
                    nameof(transactionsService));
        }

        // ==========================================
        // CREATE EXPENSE
        // POST: api/transactions/expenses
        // ==========================================

        [HttpPost("expenses")]
        public async Task<IActionResult> CreateExpense(
            [FromBody] TransaccionDto transaction)
        {
            try
            {
                var result = await _transactionsService
                    .CreateExpenseTransactionAsync(transaction);

                return StatusCode(
                    StatusCodes.Status201Created,
                    new
                    {
                        message = "Expense transaction created successfully.",
                        amount = result.Amount,
                        type = result.TypeTransaction.ToString(),
                        status = result.Status.ToString(),
                        date = result.Date
                    });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        // ==========================================
        // CREATE INCOME
        // POST: api/transactions/incomes
        // ==========================================

        [HttpPost("incomes")]
        public async Task<IActionResult> CreateIncome(
            [FromBody] TransaccionDto transaction)
        {
            try
            {
                var result = await _transactionsService
                    .CreateIncomeTransactionAsync(transaction);

                return StatusCode(
                    StatusCodes.Status201Created,
                    new
                    {
                        message = "Income transaction created successfully.",
                        amount = result.Amount,
                        type = result.TypeTransaction.ToString(),
                        status = result.Status.ToString(),
                        date = result.Date
                    });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        // ==========================================
        // GET TRANSACTION BY ID
        // GET: api/transactions/{id}
        // ==========================================

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    message = "Transaction ID must be greater than zero."
                });
            }

            var transaction = await _transactionsService
                .GetTransactionByIdAsync(id);

            if (transaction is null)
            {
                return NotFound(new
                {
                    message = $"Transaction with ID {id} was not found."
                });
            }

            return Ok(transaction);
        }

        // ==========================================
        // UPDATE TRANSACTION AMOUNT
        // PATCH: api/transactions/{id}/amount
        // ==========================================

        [HttpPatch("{id:int}/amount")]
        public async Task<IActionResult> UpdateAmount(
            int id,
            [FromBody] UpdateTransactionAmountDto dto)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    message = "Transaction ID must be greater than zero."
                });
            }

            try
            {
                await _transactionsService
                    .UpdateTransactionAmountAsync(id, dto.Amount);

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new
                {
                    message = ex.Message
                });
            }
        }
    }
}
