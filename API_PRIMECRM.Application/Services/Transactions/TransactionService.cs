using System;
using API_PRIMECRM.Domain.Models.Finances;
using API_PRIMECRM.Domain.Interfaces.Services;
using API_PRIMECRM.Domain.Models.Finances.Enums;
using API_PRIMECRM.Domain.Interfaces.Finance;
using API_PRIMECRM.Domain.Models.Finances.History;
using System.Net.WebSockets;
using API_PRIMECRM.Domain.DTOs.Finance;
using API_PRIMECRM.Infraestructure.Persistence.Repositories;

namespace API_PRIMECRM.Application.Services.Transactions;

public class TransactionService : ITransactionsService
{
   private readonly IITransactionRepository _transactionRepository;

    public TransactionService(
        IITransactionRepository transactionRepository)
    {
        _transactionRepository = transactionRepository
            ?? throw new ArgumentNullException(
                nameof(transactionRepository));
    }

    // ==========================================
    // CREATE EXPENSE
    // ==========================================

    public Task<Transaction> CreateExpenseTransactionAsync(
        TransaccionDto transaction)
    {
        return CreateTransactionAsync(
            transaction,
            TypeTransaction.Spent,
            FinancialTypeTransaction.SpentTransaction
        );
    }

    // ==========================================
    // CREATE INCOME
    // ==========================================

    public Task<Transaction> CreateIncomeTransactionAsync(
        TransaccionDto transaction)
    {
        return CreateTransactionAsync(
            transaction,
            TypeTransaction.Income,
            FinancialTypeTransaction.IncomeTransaction
        );
    }

    // ==========================================
    // PRIVATE CREATE METHOD
    // ==========================================

    private async Task<Transaction> CreateTransactionAsync(
        TransaccionDto transaction,
        TypeTransaction type,
        FinancialTypeTransaction financialType)
    {
        ArgumentNullException.ThrowIfNull(transaction);

        if (transaction.Amount == 0m)
        {
            throw new ArgumentOutOfRangeException(
                nameof(transaction.Amount),
                "Transaction amount cannot be zero.");
        }

        // Normalize amount according to transaction type
        decimal amount = type switch
        {
            TypeTransaction.Income =>
                Math.Abs(transaction.Amount),

            TypeTransaction.Spent =>
                -Math.Abs(transaction.Amount),

            _ => throw new ArgumentOutOfRangeException(
                nameof(type),
                "Invalid transaction type.")
        };

        var transactionDate = DateTime.UtcNow;

        var newTransaction = new Transaction
        {
            Descriptions = transaction.Descriptions,
            Category = transaction.Category,
            Amount = amount,
            TypeTransaction = type,
            Status = Status.Pending,
            Date = transactionDate,

            FinancialTransactionsHistory =
                new FinancialTransactionsHistory
                {
                    AmountTransaction = amount,
                    TypeTransaction = financialType,
                    PaymentStatus = Status.Pending,
                    Date = transactionDate
                }
        };

        await _transactionRepository.AddTransactionAsync(
            newTransaction);

        return newTransaction;
    }

    // ==========================================
    // GET TRANSACTION BY ID
    // ==========================================

    public async Task<Transaction?> GetTransactionByIdAsync(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(id),
                "Transaction ID must be greater than zero.");
        }

        return await _transactionRepository
            .GetTransactionForUpdateByIdAsync(id);
    }

    // ==========================================
    // UPDATE TRANSACTION AMOUNT
    // ==========================================

    public async Task UpdateTransactionAmountAsync(
        int id,
        decimal amount)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(id),
                "Transaction ID must be greater than zero.");
        }

        if (amount == 0m)
        {
            throw new ArgumentOutOfRangeException(
                nameof(amount),
                "Transaction amount cannot be zero.");
        }

        var transaction = await _transactionRepository
            .GetTransactionForUpdateByIdAsync(id);

        if (transaction is null)
        {
            throw new KeyNotFoundException(
                $"Transaction with ID {id} was not found.");
        }

        // Preserve the original transaction type
        decimal normalizedAmount = transaction.TypeTransaction switch
        {
            TypeTransaction.Income => Math.Abs(amount),

            TypeTransaction.Spent => -Math.Abs(amount),

            _ => throw new InvalidOperationException(
                "Unsupported transaction type.")
        };

        if (transaction.FinancialTransactionsHistory is null)
        {
            throw new InvalidOperationException(
                "The financial history associated with this transaction was not found.");
        }

        transaction.Amount = normalizedAmount;

        transaction.FinancialTransactionsHistory.AmountTransaction =
            normalizedAmount;

        await _transactionRepository.UpdateTransactionAmountAsync(transaction);
    }
}
