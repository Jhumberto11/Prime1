using System;
using API_PRIMECRM.Domain.Models.Finances;
using API_PRIMECRM.Domain.Interfaces.Services;
using API_PRIMECRM.Domain.Models.Finances.Enums;
using API_PRIMECRM.Domain.Interfaces.Finance;
using API_PRIMECRM.Domain.Models.Finances.History;
using System.Net.WebSockets;
using API_PRIMECRM.Domain.DTOs.Finance;

namespace API_PRIMECRM.Application.Services.Transactions;

public class TransactionService : ITransactionService
{
    private readonly IITransactionRepository _transactionRepository;

    public TransactionService(
        IITransactionRepository transactionRepository)
    {
        _transactionRepository = transactionRepository
            ?? throw new ArgumentNullException(
                nameof(transactionRepository));
    }

    public async Task AddTransactionAsync(TransaccionDto transactionDto)
    {
        ArgumentNullException.ThrowIfNull(transactionDto);

        if (transactionDto.Amount == 0m)
            throw new ArgumentException(
                "El monto no puede ser cero.",
                nameof(transactionDto.Amount));

        if (!Enum.IsDefined(transactionDto.TypeTransaction))
            throw new ArgumentException(
                "El tipo de transacción no es válido.",
                nameof(transactionDto.TypeTransaction));

        // Normalizar el signo según el tipo de transacción
        decimal amount = transactionDto.TypeTransaction == TypeTransaction.Income
            ? Math.Abs(transactionDto.Amount)
            : -Math.Abs(transactionDto.Amount);

        var financialType = transactionDto.TypeTransaction switch
        {
            TypeTransaction.Income =>
                FinancialTypeTransaction.IncomeTransaction,


            _ =>
                FinancialTypeTransaction.SpentTransaction
        };

        var transactionToAdd = new Transaction
        {
            Amount = amount,
            Category = transactionDto.Category,
            Descriptions = transactionDto.Descriptions,
            TypeTransaction = transactionDto.TypeTransaction,
            Status = transactionDto.Status,

            FinancialTransactionsHistory = new FinancialTransactionsHistory
            {
                AmountTransaction = amount,
                PaymentStatus = transactionDto.Status,
                TypeTransaction = financialType
            }
        };

        await _transactionRepository.AddTransactionAsync(transactionToAdd);
    }

 

    public async Task<IEnumerable<Transaction>>
        GetAllTransactionsAsync()
    {
        var transactions =
            await _transactionRepository.GetAllTransactionsAsync();

        return transactions ?? Enumerable.Empty<Transaction>();
    }

    public async Task<Transaction> GetTransactionByIdAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(id),
                "El ID debe ser mayor que cero.");

        var transaction =
            await _transactionRepository
                .GetTransactionForUpdateByIdAsync(id);

        return transaction
            ?? throw new KeyNotFoundException(
                $"No se encontró la transacción {id}.");
    }

    public async Task DeleteTransactionAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(id),
                "El ID debe ser mayor que cero.");

        var transaction =
            await _transactionRepository
                .GetTransactionForUpdateByIdAsync(id);

        if (transaction is null)
            throw new KeyNotFoundException(
                $"No se encontró la transacción {id}.");

        // IMPORTANTE:
        // Sustituir por una anulación o reversión auditada
        // antes de usar esta operación en producción.
        await _transactionRepository
            .DeleteTransactionAsync(transaction);
    }
}
