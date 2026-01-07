using DigitalPettyCashLedger;
using System;
using System.Collections.Generic;

namespace DigitalPettyCashLedgerApp
{
    /// <summary>
    /// Provides the entry point for the application and demonstrates basic usage of the ledger and transaction classes.
    /// </summary>
    /// <remarks>The Program class creates and manages income and expense ledgers, adds sample transactions,
    /// displays transaction summaries, and calculates totals and balances. This class is intended for demonstration and
    /// testing purposes, illustrating how to use the ledger and transaction APIs together.</remarks>
    class Program
    {
        /// <summary>
        /// Serves as the entry point for the application.
        /// </summary>
        /// <remarks>This method demonstrates the creation and usage of income and expense ledgers, adds
        /// sample transactions, calculates totals, and displays a summary of all transactions and balances. It is
        /// intended for demonstration or testing purposes and is not intended to be called directly by user
        /// code.</remarks>
        static void Main()
        {
            // Create ledgers
            Ledger<IncomeTransaction> incomeLedger = new Ledger<IncomeTransaction>();
            Ledger<ExpenseTransaction> expenseLedger = new Ledger<ExpenseTransaction>();

            // Add income
            incomeLedger.AddEntry(
                new IncomeTransaction(1, 500m, "Petty cash replenishment", "Main Cash")
            );

            // Add expenses
            expenseLedger.AddEntry(
                new ExpenseTransaction(1, 20m, "Bought pens & paper", "Stationery")
            );

            expenseLedger.AddEntry(
                new ExpenseTransaction(2, 15m, "Snacks for team", "Food")
            );
 
            // Polymorphic display
            Console.WriteLine("---- Transaction Summary ----");
            List<Transaction> allTransactions = new List<Transaction>();
            allTransactions.AddRange(incomeLedger.GetAll());
            allTransactions.AddRange(expenseLedger.GetAll());

            foreach (var txn in allTransactions)
            {
                Console.WriteLine(txn.GetSummary());
            }

            // Calculation OUTSIDE Ledger
            decimal totalIncome = LedgerCalculator.CalculateTotal(incomeLedger.GetAll());
            decimal totalExpense = LedgerCalculator.CalculateTotal(expenseLedger.GetAll());
            decimal balance = totalIncome - totalExpense;

            // Display totals
            Console.WriteLine("\n---- Totals ----");
            Console.WriteLine($"Total Income  : {totalIncome}");
            Console.WriteLine($"Total Expense : {totalExpense}");
            Console.WriteLine($"Net Balance   : {balance}");
        }
    }
}
