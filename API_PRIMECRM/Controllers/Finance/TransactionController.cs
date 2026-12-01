using API_PRIMECRM.Domain.DTOs.Finance;
using API_PRIMECRM.Domain.Interfaces.Services;
using API_PRIMECRM.Domain.Models.Finances;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API_PRIMECRM.Controllers.Finance
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionController : ControllerBase
    {

        private readonly ITransactionService _transactionService;

        public TransactionController(
            ITransactionService transactionService)
        {
            _transactionService = transactionService;
        }

        // GET: api/transactions
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Transaction>>> GetAll()
        {
            var transactions = await _transactionService
                .GetAllTransactionsAsync();

            return Ok(transactions);
        }

        // GET: api/transactions/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Transaction>> GetById(int id)
        {
            if (id <= 0)
                return BadRequest(new
                {
                    message = "El ID debe ser mayor que cero."
                });

            try
            {
                var transaction = await _transactionService
                    .GetTransactionByIdAsync(id);

                return Ok(transaction);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new
                {
                    message = ex.Message
                });
            }
        }

        // POST: api/transactions
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] TransaccionDto dto)
        {
            try
            {
                await _transactionService.AddTransactionAsync(dto);

                return StatusCode(
                    StatusCodes.Status201Created,
                    new
                    {
                        message = "Transacción registrada correctamente."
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

        // DELETE: api/transactions/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest(new
                {
                    message = "El ID debe ser mayor que cero."
                });

            try
            {
                await _transactionService
                    .DeleteTransactionAsync(id);

                return NoContent();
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
