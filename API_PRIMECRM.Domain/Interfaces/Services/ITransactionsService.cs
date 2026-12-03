using System;
using API_PRIMECRM.Domain.DTOs.Finance;
using API_PRIMECRM.Domain.Models.Finances;

namespace API_PRIMECRM.Domain.Interfaces.Services;

public interface ITransactionsService
{
    public Task<Transaction> CreateExpenseTransactionAsync(TransaccionDto transaction);

    public Task<Transaction> CreateIncomeTransactionAsync(TransaccionDto transaction);

    public Task<Transaction?> GetTransactionByIdAsync(int id);
    public Task UpdateTransactionAmountAsync(int id, decimal amount);
}
