using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalPettyCashLedger
{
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
