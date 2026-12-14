# Bank Management System — College Mini Project Documentation (C# & .NET 8)

---

## 1. Project Synopsis
The **Bank Management System** is a menu-driven **C# / .NET 8 Console Application** built to simulate core retail banking operations in a reliable, user-friendly terminal interface. Customers can open Savings or Current accounts with auto-generated account numbers, check account details, deposit and withdraw funds safely with negative-balance prevention, transfer money between registered accounts, inspect detailed transaction histories, and view all bank accounts. All accounts and transaction records are persisted locally in a structured JSON file (`Data/bank_data.json`) using built-in `System.Text.Json`, requiring zero external database setup.

---

## 2. Introduction
Manual record-keeping in banking is error-prone, slow, and difficult to audit. Modern banking software relies on Object-Oriented Programming (OOP) principles to model real-world entities—such as customer accounts and financial transactions—while enforcing strict validation rules so balances remain accurate at all times.

This mini project demonstrates how a clean, modular C# application can implement end-to-end banking workflows using classes, encapsulation, collections, exception handling, and JSON file persistence.

---

## 3. Objectives
- To build a working, menu-driven banking application in **C#** using the **.NET 8 SDK**.
- To automate account creation with sequential, unique account numbers (starting from `1001`).
- To enforce business rules such as positive transaction amounts, valid phone numbers, and strict insufficient-funds protection (preventing negative balances).
- To support atomic fund transfers between two registered accounts with full debit/credit audit entries.
- To store and reload accounts and transaction history across sessions using JSON file handling (`Data/bank_data.json`).
- To demonstrate core C# OOP concepts in a clean, beginner-friendly folder structure.

---

## 4. Software and Hardware Requirements

### Software Requirements
- **Operating System:** Windows 10 / Windows 11 (or Linux / macOS with .NET 8)
- **Programming Language:** C# 12
- **Runtime / SDK:** .NET 8.0 SDK (`8.0.428` verified)
- **Code Editor / IDE:** Visual Studio Code
- **Terminal:** Windows Command Prompt, PowerShell, or VS Code Integrated Terminal
- **Storage Format:** Built-in `System.Text.Json` (JSON file persistence, no external DB required)

### Hardware Requirements
- **Processor:** Intel Core i3 / AMD Ryzen 3 or higher (64-bit)
- **RAM:** 4 GB minimum (8 GB recommended)
- **Disk Space:** ~1 GB free space for .NET SDK and project files
- **Display:** Standard monitor supporting 1024×768 resolution or higher

---

## 5. System Modules

1. **Create New Account (`BankService.CreateAccount`):**
   Captures customer name, 10–15 digit phone number, account type (`Savings` or `Current`), and non-negative initial deposit; auto-generates an account number (`1001`, `1002`, ...) and logs an `Initial Deposit` transaction if the opening deposit is greater than zero.
2. **View Account Details (`BankService.FindAccount`):**
   Searches for a registered account by account number and prints customer info, account type, current balance, and opening timestamp.
3. **Deposit Money (`BankService.Deposit`):**
   Validates the account number and positive deposit amount, updates balance safely, and records a `Deposit` transaction.
4. **Withdraw Money (`BankService.Withdraw`):**
   Checks account existence, positive amount, and sufficient balance before deducting funds; rejects withdrawals exceeding available balance.
5. **Transfer Money (`BankService.Transfer`):**
   Transfers funds between two distinct registered accounts, deducts from sender, credits receiver (with rollback safety on failure), and logs both `Transfer Out` and `Transfer In` records.
6. **Transaction History (`BankService.GetTransactionHistory`):**
   Displays chronological (newest first) deposits, withdrawals, and transfers with unique transaction IDs (`TXN-...`), timestamps, amounts, post-transaction balances, and descriptions—either for one account or across all accounts.
7. **Display All Accounts (`BankService.GetAllAccounts`):**
   Lists every registered bank account in a formatted table along with total account count and total bank balance.
8. **Exit (`Program.Main` & `BankService.SaveData`):**
   Flushes saved state to `Data/bank_data.json` and cleanly terminates the application.

---

## 6. Concepts of C# Used

| C# Concept | Where Implemented | Purpose |
| :--- | :--- | :--- |
| **Classes & Objects** | `BankAccount`, `Transaction`, `BankService`, `BankStorageData`, `Program` | Models real-world banking entities and separates UI, logic, and storage. |
| **Constructors** | `BankAccount(...)`, `Transaction(...)`, `BankService(...)` | Validates initial object state and loads saved JSON data on startup. |
| **Encapsulation** | `private set` on `Balance` & `AccountNumber`; `private _storage` in `BankService` | Prevents arbitrary external balance changes; forces all updates through `Deposit()` / `Withdraw()`. |
| **Properties** | `CustomerName`, `PhoneNumber`, `AccountType`, `Balance`, `DataFilePath` | Provides clean, controlled access to object attributes. |
| **Methods** | `Deposit()`, `Withdraw()`, `Transfer()`, `GetTransactionHistory()` | Organizes reusable business operations into single-purpose functions. |
| **Lists & Collections** | `List<BankAccount>`, `List<Transaction>`, `IReadOnlyList<BankAccount>`, LINQ | Stores accounts/transactions in memory and filters/sorts history queries. |
| **Loops** | `while (running)`, input-retry `while (true)`, `foreach` loops | Drives the persistent menu, re-prompts invalid input, and renders tables. |
| **Conditional Statements** | `switch (choice)`, `if / else` guards | Routes menu options and validates amounts, phone numbers, and balances. |
| **Exception Handling** | `try / catch` for `FormatException`, `ArgumentException`, `InvalidOperationException`, `KeyNotFoundException`, `IOException` | Prevents crashes and displays user-friendly `[ERROR]` messages. |
| **File Handling** | `Directory.CreateDirectory`, `File.ReadAllText`, `File.WriteAllText`, `JsonSerializer` | Persists and reloads all bank data in `Data/bank_data.json`. |

---

## 7. Sample Outputs (Observed Test Run)

```text
========================================
          BANK MANAGEMENT SYSTEM
========================================

1. Create New Account
2. View Account Details
3. Deposit Money
4. Withdraw Money
5. Transfer Money
6. Transaction History
7. Display All Accounts
8. Exit

Enter your choice: 1
--- Create New Account ---
Enter Customer Full Name: Atharv Iyengar
Enter Phone Number (10-15 digits): 9876543210
Select Account Type:
  1. Savings
  2. Current
Choice (1 or 2): 1
Enter Initial Deposit Amount (Rs.): 5000
[SUCCESS] Account created successfully!
----------------------------------------
Account Number : 1001
Customer Name  : Atharv Iyengar
Phone Number   : 9876543210
Account Type   : Savings
Balance        : Rs. 5,000.00
Opened On      : 2026-12-14 17:32:48
----------------------------------------

--- Deposit Money ---
Enter Account Number: 1001
Enter Deposit Amount (Rs.): 1500
[SUCCESS] Deposited Rs. 1,500.00 into Account #1001.
Transaction ID  : TXN-26BABA8E
Updated Balance : Rs. 6,500.00

--- Withdraw Money (Insufficient Funds Check) ---
Enter Account Number: 1001
Enter Withdrawal Amount (Rs.): 10000
[ERROR] Insufficient balance. Available balance is Rs. 6,500.00.

--- Withdraw Money (Valid) ---
Enter Account Number: 1001
Enter Withdrawal Amount (Rs.): 2000
[SUCCESS] Withdrew Rs. 2,000.00 from Account #1001.
Transaction ID  : TXN-1E707924
Updated Balance : Rs. 4,500.00

--- Transfer Money ---
Enter Sender Account Number: 1001
Enter Receiver Account Number: 1002
Enter Transfer Amount (Rs.): 1500
[SUCCESS] Successfully transferred Rs. 1,500.00 from #1001 to #1002.
Debit Ref  : TXN-B89C8F42 | Sender New Balance   : Rs. 3,000.00
Credit Ref : TXN-10F51EC3 | Receiver New Balance : Rs. 4,500.00

--- Transaction History ---
Txn ID         Date & Time         A/C No   Type              Amount (Rs.)  Balance (Rs.)  Details
---------------------------------------------------------------------------------------------------------
TXN-10F51EC3   2026-12-14 17:32:48 1002     Transfer In           1,500.00       4,500.00  Received from A/C 1001 (Atharv Iyengar)
TXN-B89C8F42   2026-12-14 17:32:48 1001     Transfer Out          1,500.00       3,000.00  Transferred to A/C 1002 (Priya Sharma)
TXN-1E707924   2026-12-14 17:32:48 1001     Withdrawal            2,000.00       4,500.00  Cash withdrawal
TXN-26BABA8E   2026-12-14 17:32:48 1001     Deposit               1,500.00       6,500.00  Cash deposit
TXN-0C42611B   2026-12-14 17:32:48 1002     Initial Deposit       3,000.00       3,000.00  Account opened (Current)
TXN-8BA5E243   2026-12-14 17:32:48 1001     Initial Deposit       5,000.00       5,000.00  Account opened (Savings)

--- All Registered Bank Accounts ---
A/C No     Customer Name          Phone           Type         Balance (Rs.)  Opened On
------------------------------------------------------------------------------------------
1001       Atharv Iyengar         9876543210      Savings           3,000.00  2026-12-14
1002       Priya Sharma           9123456780      Current           4,500.00  2026-12-14
------------------------------------------------------------------------------------------
Total Accounts: 2 | Total Bank Balance: Rs. 7,500.00
```

---

## 8. Conclusion
The **Bank Management System** successfully implements all core customer account operations, transfer atomicity, balance safeguards, and JSON persistence in a clean C# / .NET 8 console application. It provides a practical, well-structured foundation for learning Object-Oriented Programming, collection processing, exception handling, and file I/O in .NET.
