using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalPettyCashLedger
{
    /// <summary>
    /// Represents a financial transaction that records an expense, including its category and details.
    /// </summary>
    /// <remarks>Use this class to model outgoing payments or costs, associating each expense with a specific
    /// category for reporting or analysis. Inherits common transaction properties and behavior from the Transaction
    /// base class.</remarks>
    public class ExpenseTransaction : Transaction
    {
        public string Category { get; set; } // Category of the expense (e.g., Stationery, Food)

        public ExpenseTransaction(int id, decimal amount, string description, string category)
            : base(id, amount, description)
        {
            Category = category;
        }

        /// <summary>
        /// Returns a formatted summary string containing the expense date, category, amount, and description.
        /// </summary>
        /// <returns>A string in the format "[EXPENSE] {date} | {category} | {amount} | {description}", where {date} is the
        /// expense date, {category} is the expense category, {amount} is the expense amount formatted as currency, and
        /// {description} is the expense description.</returns>
        public override string GetSummary()
        {
            return $"[EXPENSE] {Date.ToShortDateString()} | {Category} | {Amount} | {Description}";
        }
    }
}
