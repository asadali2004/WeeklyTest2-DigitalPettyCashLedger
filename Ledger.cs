using System;
using System.Collections.Generic;
using System.Linq;

namespace DigitalPettyCashLedger
{
    /// <summary>
    /// Represents a collection of transactions, providing methods to add entries and retrieve transaction data.
    /// </summary>
    /// <remarks>Use this class to store and manage a set of transactions of a specific type. The ledger
    /// maintains all entries in memory and provides methods to query transactions by date, calculate the total amount,
    /// and retrieve all entries. This class is not thread-safe.</remarks>
    /// <typeparam name="T">The type of transaction contained in the ledger. Must derive from <see cref="Transaction"/>.</typeparam>
    public class Ledger<T> where T : Transaction
    {
        private readonly List<T> entries = new();

        public void AddEntry(T entry)
        {
            entries.Add(entry);
        }

        public List<T> GetTransactionsByDate(DateTime date)
        {
            return entries
                .Where(e => e.Date.Date == date.Date)
                .ToList();
        }

        
        public IReadOnlyList<T> GetAll()
        {
            return entries.AsReadOnly();
        }
    }
}