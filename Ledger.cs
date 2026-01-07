using System;
using System.Collections.Generic;
using System.Linq;

namespace DigitalPettyCashLedger
{
    /// <summary>
    /// Represents a ledger that stores and manages a collection of transaction entries of a specified type.
    /// </summary>
    /// <remarks>The Ledger<T> class provides methods to add new transaction entries and retrieve transactions
    /// by date or as a complete list. It is designed to work with any transaction type that derives from Transaction,
    /// allowing for flexible use in various financial or record-keeping scenarios.</remarks>
    /// <typeparam name="T">The type of transaction stored in the ledger. Must inherit from the Transaction class.</typeparam>
    public class Ledger<T> where T : Transaction
    {
        private readonly List<T> entries = new(); // Internal list to store transaction entries

        // Add a new transaction entry to the ledger
        public void AddEntry(T entry)
        {
            entries.Add(entry);
        }

        // Retrieve transactions by date
        public List<T> GetTransactionsByDate(DateTime date)
        {
            return entries
                .Where(e => e.Date.Date == date.Date)
                .ToList();
        }

        // Retrieve all transactions in the ledger
        public IReadOnlyList<T> GetAll()
        {
            return entries.AsReadOnly();
        }
    }
}