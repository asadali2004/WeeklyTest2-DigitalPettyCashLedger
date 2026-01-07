using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace DigitalPettyCashLedger
{
    /// <summary>
    /// Represents a financial transaction with an identifier, date, amount, and description. This is an abstract base
    /// class for specific types of transactions.
    /// </summary>
    /// <remarks>Derived classes should implement the GetSummary method to provide a formatted summary of the
    /// transaction. The Transaction class provides common properties for transaction records and is intended to be
    /// extended for different transaction types.</remarks>
  public abstract class Transaction: IReportable
    {
        public int Id { get; set; } // Unique identifier for the transaction
        public DateTime Date { get; set; } // Date of the transaction
        public decimal Amount { get; set; } // Amount of the transaction
        public string Description { get; set; } // Description of the transaction


        // Constructor
        protected Transaction(int id, decimal amount, string description)
        {
            Id = id;
            Date = DateTime.Now;
            Amount = amount;
            Description = description;
        }

        // Abstract method to get a summary of the transaction
        public abstract string GetSummary();
    }
}