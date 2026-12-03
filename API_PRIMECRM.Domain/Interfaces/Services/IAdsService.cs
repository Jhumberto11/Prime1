using System;

namespace API_PRIMECRM.Domain.Interfaces.Services;

public interface IAdsService
{
    public Task AddAdsExpenseAsync(AdsTransactionDto adsTransactionDto);

}
