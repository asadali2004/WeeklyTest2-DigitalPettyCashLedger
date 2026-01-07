# Digital Petty Cash Ledger System

## 📌 Project Description

The **Digital Petty Cash Ledger System** is a C# console-based application designed to demonstrate clean object-oriented architecture and type-safe financial transaction handling. The system models a real-world petty cash process where a custodian records **income (replenishments)** and **expenses**, and the application calculates totals and the remaining balance.

This project focuses on **software design principles rather than UI**, showcasing concepts such as **abstraction, inheritance, polymorphism, generics, and separation of concerns**. All data is managed **in-memory** with no external database or file storage.

---

## 🎯 Key Objectives

* Demonstrate **OOP concepts** using a real business use case
* Use **Generics** to enforce compile-time type safety
* Separate **data storage** and **business calculation logic**
* Provide clean, readable, and extensible code suitable for academic evaluation and interviews

---

## 🧱 System Design Overview

### Core Components

* **Transaction (Abstract Class)**
  Defines common properties like `Id`, `Date`, `Amount`, and `Description`.

* **IncomeTransaction / ExpenseTransaction**
  Specialized transaction types inheriting from `Transaction`.

* **Ledger<T> (Generic Class)**
  Stores transactions of a specific type (`IncomeTransaction` or `ExpenseTransaction`) in memory.

* **LedgerCalculator (Static Service Class)**
  Performs calculation logic (total income, total expense) outside the ledger to follow the **Single Responsibility Principle**.

* **Program.cs**
  Acts as the client/driver code to demonstrate the use case flow.

---

## 🔁 Use Case Implemented

**Use Case:** Record and Balance Petty Cash
**Actor:** Petty Cash Custodian

Flow:

1. Initialize separate ledgers for income and expenses
2. Record a cash replenishment (income)
3. Record multiple minor expenses
4. Display all transactions using polymorphism
5. Calculate total income, total expenses, and net balance

---

## 🧠 Concepts Demonstrated

* ✅ Abstraction (Abstract base class)
* ✅ Inheritance (Income & Expense transactions)
* ✅ Polymorphism (Common interface with different behavior)
* ✅ Generics with constraints (`Ledger<T>`)
* ✅ Separation of Concerns (Ledger vs Calculator)
* ✅ Compile-time type safety

---

## ▶ Sample Output

```
---- Transaction Summary ----
[INCOME] 07-01-2026 | Main Cash | 500 | Petty cash replenishment
[EXPENSE] 07-01-2026 | Stationery | 20 | Bought pens & paper
[EXPENSE] 07-01-2026 | Food | 15 | Snacks for team

---- Totals ----
Total Income  : 500
Total Expense : 35
Net Balance   : 465
```

---

## 🚀 How to Run

1. Clone the repository
2. Open the solution in **Visual Studio**
3. Build the solution
4. Run the project (Console Application)

---

## 🧪 Notes

* No database or file I/O is used
* All data is stored in memory
* The project is intended for **learning, academic submission, and interview preparation**

---

## 📚 Ideal For

* C# / .NET learners
* OOP and Generics practice
* Software architecture viva / exams
* Clean code demonstrations

---

## 🏁 Conclusion

This project demonstrates how a simple financial use case can be modeled using professional software design principles. The design is modular, extensible, and aligned with real-world enterprise patterns, making it a strong foundation for further enhancements.

---

⭐ *If you find this project useful, feel free to star the repository!*
