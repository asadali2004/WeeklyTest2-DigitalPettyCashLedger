using System.Collections.Generic;
using System.Linq;

namespace DigitalPettyCashLedger
{
    /// <summary>
    /// Provides static methods for performing calculations on collections of ledger transactions.
    /// </summary>
    public static class LedgerCalculator
    {
        // Calculate the total amount of a collection of transactions
        public static decimal CalculateTotal<T>(IEnumerable<T> transactions)
            where T : Transaction
        {
            return transactions.Sum(t => t.Amount);
        }
    }
}