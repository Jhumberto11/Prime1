using System;
using API_PRIMECRM.Domain.Interfaces.Finance;
using API_PRIMECRM.Domain.Models.Finances;
using PrimeCRM_Api.Infraestructure.Persistence;

namespace API_PRIMECRM.Infraestructure.Persistence.Repositories.Finance;

public class AdsRepository : IAdsRepository
{
    private readonly AppDbContext _context;
    public AdsRepository( AppDbContext context)
    {
        _context = context;
    {
    }

    public async Task AddAdsExpenseAsync(AdsTransactions adsTransaction)
    {
        var result = await _context.AdsTransactions.Add(adsTransaction);
        await _context.SaveChangesAsync();
        return result;
    }
}
