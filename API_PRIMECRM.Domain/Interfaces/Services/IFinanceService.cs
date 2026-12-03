using System;

namespace API_PRIMECRM.Domain.Interfaces.Services;

public interface IFinanceService
{

    public Task<decimal> GetActualBalanceAsync();
}
