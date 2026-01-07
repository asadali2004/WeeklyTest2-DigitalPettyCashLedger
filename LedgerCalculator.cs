using System.Collections.Generic;
using System.Linq;

namespace DigitalPettyCashLedger
{
    public static class LedgerCalculator
    {
        public static decimal CalculateTotal<T>(IEnumerable<T> transactions)
            where T : Transaction
        {
            return transactions.Sum(t => t.Amount);
        }
    }
}
