using API_PRIMECRM.Domain.Models.Finances.Enums;
using API_PRIMECRM.Domain.Models.Finances.History;
using System;
using System.Collections.Generic;
using System.Text;

namespace API_PRIMECRM.Domain.Models.Finances
{
    public class Transaction
    {

        public int Id { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow;
        public string Descriptions { get; set; } = string.Empty;
        public CategoryTransaction Category { get; set; }
        public decimal Amount { get; set; }
        public TypeTransaction TypeTransaction { get; set; }
        public Status Status { get; set; } = Status.Pending;

        public int FinancialTransactionsHistoryId { get; set; }
        public FinancialTransactionsHistory FinancialTransactionsHistory { get; set; } = new FinancialTransactionsHistory();


    }
}
