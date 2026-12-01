using API_PRIMECRM.Domain.DTOs.Finance;
using API_PRIMECRM.Domain.Models.Finances;
using System;
using System.Collections.Generic;
using System.Text;

namespace API_PRIMECRM.Domain.Interfaces.Services
{
    public interface ITransactionService
    {
        public Task AddTransactionAsync(TransaccionDto transactionDto);
        public Task<Transaction> GetTransactionByIdAsync(int id);
        public Task<IEnumerable<Transaction>> GetAllTransactionsAsync();
        public Task DeleteTransactionAsync(int id);
  
    }
}
