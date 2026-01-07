using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalPettyCashLedger
{
    /// <summary>
    /// Represents a financial transaction that records income, including details about the source of the funds.
    /// </summary>
    /// <remarks>Use this class to track incoming funds in financial applications, such as accounting or
    /// budgeting systems. The income source can be specified to distinguish between different types of income (for
    /// example, cash, bank transfer, or other sources). Inherits common transaction properties and behavior from the
    /// Transaction base class.</remarks>
    public class IncomeTransaction : Transaction
    {
        public string Source { get; set; } // Source of the income (e.g., Main Cash, Bank Transfer)

        // Constructor
        public IncomeTransaction(int id, decimal amount, string description, string source)
            : base(id, amount, description)
        {
            Source = source;
        }

        // Override method to get a summary of the income transaction
        public override string GetSummary()
        {
            return $"[INCOME] {Date.ToShortDateString()} | {Source} | {Amount} | {Description}";
        }
    }
}