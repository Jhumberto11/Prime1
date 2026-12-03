using API_PRIMECRM.Domain.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API_PRIMECRM.Controllers.Finance
{
    [Route("api/[controller]")]
    [ApiController]
    public class FinanceController : ControllerBase
    {
        private readonly IFinanceService _financeService;

        public FinanceController(IFinanceService financeService)
        {
            _financeService = financeService
                ?? throw new ArgumentNullException(
                    nameof(financeService));
        }

        public async Task<IActionResult> GetActualBalance()
        {
            try
            {
                var balance = await _financeService.GetActualBalanceAsync();
                return Ok(new { balance });
            }
            catch (InvalidOperationException ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = ex.Message
                });
            }
        }
    }
}
