using System;
using API_PRIMECRM.Domain.Interfaces.Services;

namespace API_PRIMECRM.Application.Services.Transactions;

public class FinanceService : IFinanceService
{
    private readonly IFinanceRepository _financeRepository;
    public FinanceService(IFinanceRepository financeRepository)
    {
        _financeRepository = financeRepository;
    }

    public async Task<decimal> GetActualBalanceAsync()
    {
        var balance = await _financeRepository.GetCapitalBalanceAsync();
        if(balance == null)
        {
            throw new InvalidOperationException("No se pudo obtener el balance actual.");
        }
        return balance;
    }
}
