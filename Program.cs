using System.Text.RegularExpressions;
using BankManagementSystem.Models;
using BankManagementSystem.Services;

namespace BankManagementSystem;

public static class Program
{
    public static void Main(string[] args)
    {
        var bankService = new BankService();
        bool running = true;

        while (running)
        {
            DisplayMenu();
            string? choice = Console.ReadLine()?.Trim();
            Console.WriteLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        HandleCreateAccount(bankService);
                        break;
                    case "2":
                        HandleViewAccount(bankService);
                        break;
                    case "3":
                        HandleDeposit(bankService);
                        break;
                    case "4":
                        HandleWithdraw(bankService);
                        break;
                    case "5":
                        HandleTransfer(bankService);
                        break;
                    case "6":
                        HandleTransactionHistory(bankService);
                        break;
                    case "7":
                        HandleDisplayAllAccounts(bankService);
                        break;
                    case "8":
                        bankService.SaveData();
                        Console.WriteLine("All data saved. Thank you for using Bank Management System. Goodbye!");
                        running = false;
                        break;
                    default:
                        PrintError("Invalid choice. Please enter a number between 1 and 8.");
                        break;
                }
            }
            catch (Exception ex) when (ex is FormatException or ArgumentException or InvalidOperationException or KeyNotFoundException or IOException)
            {
                PrintError(ex.Message);
            }

            if (running)
            {
                Console.WriteLine();
            }
        }
    }

    private static void DisplayMenu()
    {
        Console.WriteLine("========================================");
        Console.WriteLine("          BANK MANAGEMENT SYSTEM");
        Console.WriteLine("========================================");
        Console.WriteLine();
        Console.WriteLine("1. Create New Account");
        Console.WriteLine("2. View Account Details");
        Console.WriteLine("3. Deposit Money");
        Console.WriteLine("4. Withdraw Money");
        Console.WriteLine("5. Transfer Money");
        Console.WriteLine("6. Transaction History");
        Console.WriteLine("7. Display All Accounts");
        Console.WriteLine("8. Exit");
        Console.WriteLine();
        Console.Write("Enter your choice: ");
    }

    private static void HandleCreateAccount(BankService bankService)
    {
        Console.WriteLine("--- Create New Account ---");
        string name = ReadRequiredText("Enter Customer Full Name: ");
        string phone = ReadValidPhoneNumber("Enter Phone Number (10-15 digits): ");
        AccountType accountType = ReadAccountType();
        decimal initialDeposit = ReadNonNegativeDecimal("Enter Initial Deposit Amount (Rs.): ");

        BankAccount created = bankService.CreateAccount(name, phone, accountType, initialDeposit);

        PrintSuccess("Account created successfully!");
        PrintAccountCard(created);
    }

    private static void HandleViewAccount(BankService bankService)
    {
        Console.WriteLine("--- View Account Details ---");
        int accountNumber = ReadPositiveInt("Enter Account Number: ");

        BankAccount? account = bankService.FindAccount(accountNumber);
        if (account is null)
        {
            PrintError($"Account number {accountNumber} was not found.");
            return;
        }

        PrintAccountCard(account);
    }

    private static void HandleDeposit(BankService bankService)
    {
        Console.WriteLine("--- Deposit Money ---");
        int accountNumber = ReadPositiveInt("Enter Account Number: ");
        decimal amount = ReadPositiveDecimal("Enter Deposit Amount (Rs.): ");

        Transaction txn = bankService.Deposit(accountNumber, amount);
        PrintSuccess($"Deposited Rs. {txn.Amount:N2} into Account #{txn.AccountNumber}.");
        Console.WriteLine($"Transaction ID  : {txn.TransactionId}");
        Console.WriteLine($"Updated Balance : Rs. {txn.BalanceAfter:N2}");
    }

    private static void HandleWithdraw(BankService bankService)
    {
        Console.WriteLine("--- Withdraw Money ---");
        int accountNumber = ReadPositiveInt("Enter Account Number: ");
        decimal amount = ReadPositiveDecimal("Enter Withdrawal Amount (Rs.): ");

        Transaction txn = bankService.Withdraw(accountNumber, amount);
        PrintSuccess($"Withdrew Rs. {txn.Amount:N2} from Account #{txn.AccountNumber}.");
        Console.WriteLine($"Transaction ID  : {txn.TransactionId}");
        Console.WriteLine($"Updated Balance : Rs. {txn.BalanceAfter:N2}");
    }

    private static void HandleTransfer(BankService bankService)
    {
        Console.WriteLine("--- Transfer Money ---");
        int fromAccount = ReadPositiveInt("Enter Sender Account Number: ");
        int toAccount = ReadPositiveInt("Enter Receiver Account Number: ");
        decimal amount = ReadPositiveDecimal("Enter Transfer Amount (Rs.): ");

        var (debit, credit) = bankService.Transfer(fromAccount, toAccount, amount);
        PrintSuccess($"Successfully transferred Rs. {amount:N2} from #{fromAccount} to #{toAccount}.");
        Console.WriteLine($"Debit Ref  : {debit.TransactionId} | Sender New Balance   : Rs. {debit.BalanceAfter:N2}");
        Console.WriteLine($"Credit Ref : {credit.TransactionId} | Receiver New Balance : Rs. {credit.BalanceAfter:N2}");
    }

    private static void HandleTransactionHistory(BankService bankService)
    {
        Console.WriteLine("--- Transaction History ---");
        Console.Write("Enter Account Number (or press Enter for ALL accounts): ");
        string? raw = Console.ReadLine()?.Trim();

        int? accountNumber = null;
        if (!string.IsNullOrEmpty(raw))
        {
            if (!int.TryParse(raw, out int parsed) || parsed <= 0)
            {
                PrintError("Please enter a valid positive account number.");
                return;
            }
            accountNumber = parsed;
        }

        List<Transaction> transactions = bankService.GetTransactionHistory(accountNumber);
        if (transactions.Count == 0)
        {
            Console.WriteLine("No transactions found.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine("{0,-14} {1,-19} {2,-8} {3,-16} {4,13} {5,14}  {6}",
            "Txn ID", "Date & Time", "A/C No", "Type", "Amount (Rs.)", "Balance (Rs.)", "Details");
        Console.WriteLine(new string('-', 105));

        foreach (Transaction txn in transactions)
        {
            Console.WriteLine("{0,-14} {1,-19} {2,-8} {3,-16} {4,13:N2} {5,14:N2}  {6}",
                txn.TransactionId,
                txn.Date.ToString("yyyy-MM-dd HH:mm:ss"),
                txn.AccountNumber,
                txn.Type,
                txn.Amount,
                txn.BalanceAfter,
                txn.Description);
        }
    }

    private static void HandleDisplayAllAccounts(BankService bankService)
    {
        Console.WriteLine("--- All Registered Bank Accounts ---");
        IReadOnlyList<BankAccount> accounts = bankService.GetAllAccounts();

        if (accounts.Count == 0)
        {
            Console.WriteLine("No accounts registered yet. Choose option 1 to create one.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine("{0,-10} {1,-22} {2,-15} {3,-10} {4,15}  {5}",
            "A/C No", "Customer Name", "Phone", "Type", "Balance (Rs.)", "Opened On");
        Console.WriteLine(new string('-', 90));

        decimal totalFunds = 0;
        foreach (BankAccount acc in accounts)
        {
            totalFunds += acc.Balance;
            Console.WriteLine("{0,-10} {1,-22} {2,-15} {3,-10} {4,15:N2}  {5}",
                acc.AccountNumber,
                Truncate(acc.CustomerName, 20),
                acc.PhoneNumber,
                acc.AccountType,
                acc.Balance,
                acc.CreatedAt.ToString("yyyy-MM-dd"));
        }

        Console.WriteLine(new string('-', 90));
        Console.WriteLine($"Total Accounts: {accounts.Count} | Total Bank Balance: Rs. {totalFunds:N2}");
    }

    private static void PrintAccountCard(BankAccount account)
    {
        Console.WriteLine("----------------------------------------");
        Console.WriteLine($"Account Number : {account.AccountNumber}");
        Console.WriteLine($"Customer Name  : {account.CustomerName}");
        Console.WriteLine($"Phone Number   : {account.PhoneNumber}");
        Console.WriteLine($"Account Type   : {account.AccountType}");
        Console.WriteLine($"Balance        : Rs. {account.Balance:N2}");
        Console.WriteLine($"Opened On      : {account.CreatedAt:yyyy-MM-dd HH:mm:ss}");
        Console.WriteLine("----------------------------------------");
    }

    private static string ReadRequiredText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine()?.Trim();
            if (!string.IsNullOrWhiteSpace(input))
            {
                return input;
            }
            PrintError("Input cannot be empty. Please try again.");
        }
    }

    private static string ReadValidPhoneNumber(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine()?.Trim();
            if (!string.IsNullOrWhiteSpace(input) && Regex.IsMatch(input, @"^\d{10,15}$"))
            {
                return input;
            }
            PrintError("Invalid phone number. Please enter 10 to 15 digits only.");
        }
    }

    private static AccountType ReadAccountType()
    {
        while (true)
        {
            Console.WriteLine("Select Account Type:");
            Console.WriteLine("  1. Savings");
            Console.WriteLine("  2. Current");
            Console.Write("Choice (1 or 2): ");
            string? input = Console.ReadLine()?.Trim();

            if (input == "1") return AccountType.Savings;
            if (input == "2") return AccountType.Current;

            PrintError("Please enter 1 for Savings or 2 for Current.");
        }
    }

    private static int ReadPositiveInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine()?.Trim();
            if (int.TryParse(input, out int value) && value > 0)
            {
                return value;
            }
            PrintError("Please enter a valid positive whole number.");
        }
    }

    private static decimal ReadPositiveDecimal(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine()?.Trim();
            if (decimal.TryParse(input, out decimal value) && value > 0)
            {
                return decimal.Round(value, 2);
            }
            PrintError("Please enter a valid amount greater than zero.");
        }
    }

    private static decimal ReadNonNegativeDecimal(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine()?.Trim();
            if (decimal.TryParse(input, out decimal value) && value >= 0)
            {
                return decimal.Round(value, 2);
            }
            PrintError("Please enter a valid amount (0 or higher).");
        }
    }

    private static string Truncate(string value, int maxLength)
    {
        return value.Length <= maxLength ? value : value[..(maxLength - 3)] + "...";
    }

    private static void PrintSuccess(string message)
    {
        Console.WriteLine($"[SUCCESS] {message}");
    }

    private static void PrintError(string message)
    {
        Console.WriteLine($"[ERROR] {message}");
    }
}
