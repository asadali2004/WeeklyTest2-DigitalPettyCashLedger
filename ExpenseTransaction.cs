using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalPettyCashLedger
{
    /// <summary>
    /// Represents a financial transaction that records an expense, including its category and related details.
    /// </summary>
    /// <remarks>Use this class to model outgoing payments or costs within a financial tracking system.
    /// Inherits common transaction properties such as amount, date, and description from the Transaction base class,
    /// and adds a category to classify the type of expense (for example, Stationery or Food).</remarks>
    public class ExpenseTransaction : Transaction
    {
        public string Category { get; set; } // Category of the expense (e.g., Stationery, Food)

        // Constructor
        public ExpenseTransaction(int id, decimal amount, string description, string category)
            : base(id, amount, description)
        {
            Category = category;
        }

        // Override method to get a summary of the expense transaction
        public override string GetSummary()
        {
            return $"[EXPENSE] {Date.ToShortDateString()} | {Category} | {Amount} | {Description}";
        }
    }
}