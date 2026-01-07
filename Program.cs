using DigitalPettyCashLedger;
using System;
using System.Collections.Generic;

namespace DigitalPettyCashLedgerApp
{
    class Program
    {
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

            // ✅ Calculation OUTSIDE Ledger
            decimal totalIncome =
                LedgerCalculator.CalculateTotal(incomeLedger.GetAll());

            decimal totalExpense =
                LedgerCalculator.CalculateTotal(expenseLedger.GetAll());

            decimal balance = totalIncome - totalExpense;

            Console.WriteLine("\n---- Totals ----");
            Console.WriteLine($"Total Income  : {totalIncome}");
            Console.WriteLine($"Total Expense : {totalExpense}");
            Console.WriteLine($"Net Balance   : {balance}");
        }
    }
}
