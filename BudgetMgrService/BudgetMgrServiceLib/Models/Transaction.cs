using System;
using System.Collections.Generic;

namespace BudgetMgrServiceLib.Models
{
    public record TransactionCreditDetails(IEnumerable<Transaction> Transactions, decimal Total);
    public record TransactionResults(string ResultName, IEnumerable<Transaction> Results, string DateRangeURLParam);
    public record TransactionSummary(TransactionCreditDetails Income, TransactionCreditDetails Expenditure, decimal Balance, decimal ExpSummaryPct);
    public record TransactionSummaryEntry(string Name, decimal Pct);
}