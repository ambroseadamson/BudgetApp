using System.Collections.Generic;

namespace BudgetMgrServiceLib.Models
{
    public class TestDataCfg
    {
        public int NumberOfTransactions { get; set; }

        public IEnumerable<string> MiscTransactionNames { set; get; }

        public decimal MiscTransactionValue { set; get; }

        public IEnumerable<string> Months { set; get; }
        public IEnumerable<string> Years { set; get; }
        public IEnumerable<char> CharsToRemove { set; get; }
        public DateFilterCfg DateFilter { get; set; }
    }
}