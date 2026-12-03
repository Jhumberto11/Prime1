using System;
using API_PRIMECRM.Domain.Models.Finances;

namespace API_PRIMECRM.Domain.Interfaces.Finance;

public interface IAdsRepository
{
    public Task AddAdsExpenseAsync(AdsTransactions adsTransaction);

    
    
}
