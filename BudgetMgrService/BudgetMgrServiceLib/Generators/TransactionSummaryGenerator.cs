using System.Collections.Generic;
using BudgetMgrServiceLib.Models;
using BudgetMgrServiceLib.Processors;

namespace BudgetMgrServiceLib.Generators
{
    public static class TransactionSummaryGenerator
    {
        extension(IEnumerable<Transaction> source)
        {
            public TransactionSummary GenTransactionSummaryData(IEnumerable<string> incomeGroupNames,
                                                                       IEnumerable<string> expenditureGroupNames)
            {
                var incomeDetails = source.ToCreditDetails(incomeGroupNames);
                var expenditureDetails = source.ToCreditDetails(expenditureGroupNames);

                var balance = incomeDetails.ToCreditBalance(expenditureDetails);

                var summaryPct = incomeDetails.ToExpenseSummaryPct(expenditureDetails);

                return new TransactionSummary(incomeDetails, expenditureDetails, balance, summaryPct);
            }
        }
    }
}