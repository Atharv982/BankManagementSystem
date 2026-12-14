using System.Text.Json;
using System.Text.Json.Serialization;
using BankManagementSystem.Models;

namespace BankManagementSystem.Services;

/// <summary>
/// Container object serialized to and from JSON for persistent storage.
/// </summary>
public class BankStorageData
{
    public int NextAccountNumber { get; set; } = 1001;
    public List<BankAccount> Accounts { get; set; } = new();
    public List<Transaction> Transactions { get; set; } = new();
}

/// <summary>
/// Manages bank accounts, fund operations, transaction history, and JSON file persistence.
/// </summary>
public class BankService
{
    private readonly string _dataFilePath;
    private readonly JsonSerializerOptions _jsonOptions;
    private BankStorageData _storage;

    public BankService(string? dataFilePath = null)
    {
        _dataFilePath = dataFilePath ?? Path.Combine(
            Directory.GetCurrentDirectory(),
            "Data",
            "bank_data.json");

        _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            Converters = { new JsonStringEnumConverter() }
        };

        _storage = LoadData();
    }

    public string DataFilePath => _dataFilePath;

    /// <summary>
    /// Registers a new customer account, logs any initial deposit, and saves to JSON.
    /// </summary>
    public BankAccount CreateAccount(
        string customerName,
        string phoneNumber,
        AccountType accountType,
        decimal initialDeposit)
    {
        int newAccountNumber = _storage.NextAccountNumber;
        var account = new BankAccount(
            newAccountNumber,
            customerName,
            phoneNumber,
            accountType,
            initialDeposit);

        _storage.Accounts.Add(account);
        _storage.NextAccountNumber++;

        if (initialDeposit > 0)
        {
            _storage.Transactions.Add(new Transaction(
                account.AccountNumber,
                "Initial Deposit",
                initialDeposit,
                account.Balance,
                $"Account opened ({account.AccountType})"));
        }

        SaveData();
        return account;
    }

    /// <summary>
    /// Finds an account by its unique account number, or returns null if not found.
    /// </summary>
    public BankAccount? FindAccount(int accountNumber)
    {
        return _storage.Accounts.FirstOrDefault(a => a.AccountNumber == accountNumber);
    }

    /// <summary>
    /// Deposits funds into an existing account, logs the transaction, and saves.
    /// </summary>
    public Transaction Deposit(int accountNumber, decimal amount)
    {
        BankAccount account = GetRequiredAccount(accountNumber);
        decimal newBalance = account.Deposit(amount);

        var transaction = new Transaction(
            accountNumber,
            "Deposit",
            amount,
            newBalance,
            "Cash deposit");

        _storage.Transactions.Add(transaction);
        SaveData();
        return transaction;
    }

    /// <summary>
    /// Withdraws funds from an existing account after checking balance, logs, and saves.
    /// </summary>
    public Transaction Withdraw(int accountNumber, decimal amount)
    {
        BankAccount account = GetRequiredAccount(accountNumber);
        decimal newBalance = account.Withdraw(amount);

        var transaction = new Transaction(
            accountNumber,
            "Withdrawal",
            amount,
            newBalance,
            "Cash withdrawal");

        _storage.Transactions.Add(transaction);
        SaveData();
        return transaction;
    }

    /// <summary>
    /// Atomically transfers funds between two registered accounts and records both ledger entries.
    /// </summary>
    public (Transaction Debit, Transaction Credit) Transfer(
        int fromAccountNumber,
        int toAccountNumber,
        decimal amount)
    {
        if (fromAccountNumber == toAccountNumber)
        {
            throw new ArgumentException("Source and destination accounts cannot be the same.");
        }

        BankAccount fromAccount = GetRequiredAccount(fromAccountNumber);
        BankAccount toAccount = GetRequiredAccount(toAccountNumber);

        decimal senderBalanceAfter = fromAccount.Withdraw(amount);
        decimal receiverBalanceAfter;

        try
        {
            receiverBalanceAfter = toAccount.Deposit(amount);
        }
        catch
        {
            // Roll back sender deduction if receiver credit fails
            fromAccount.Deposit(amount);
            throw;
        }

        var debitTxn = new Transaction(
            fromAccountNumber,
            "Transfer Out",
            amount,
            senderBalanceAfter,
            $"Transferred to A/C {toAccountNumber} ({toAccount.CustomerName})");

        var creditTxn = new Transaction(
            toAccountNumber,
            "Transfer In",
            amount,
            receiverBalanceAfter,
            $"Received from A/C {fromAccountNumber} ({fromAccount.CustomerName})");

        _storage.Transactions.Add(debitTxn);
        _storage.Transactions.Add(creditTxn);
        SaveData();

        return (debitTxn, creditTxn);
    }

    /// <summary>
    /// Returns transaction history for a specific account, or all transactions when null is passed.
    /// </summary>
    public List<Transaction> GetTransactionHistory(int? accountNumber = null)
    {
        IEnumerable<Transaction> query = _storage.Transactions;

        if (accountNumber.HasValue)
        {
            GetRequiredAccount(accountNumber.Value);
            query = query.Where(t => t.AccountNumber == accountNumber.Value);
        }

        return query.OrderByDescending(t => t.Date).ToList();
    }

    /// <summary>
    /// Returns a read-only snapshot of all registered accounts.
    /// </summary>
    public IReadOnlyList<BankAccount> GetAllAccounts()
    {
        return _storage.Accounts.AsReadOnly();
    }

    private BankAccount GetRequiredAccount(int accountNumber)
    {
        BankAccount? account = FindAccount(accountNumber);
        if (account is null)
        {
            throw new KeyNotFoundException($"Account number {accountNumber} was not found.");
        }
        return account;
    }

    private BankStorageData LoadData()
    {
        try
        {
            if (!File.Exists(_dataFilePath))
            {
                return new BankStorageData();
            }

            string json = File.ReadAllText(_dataFilePath);
            if (string.IsNullOrWhiteSpace(json))
            {
                return new BankStorageData();
            }

            var loaded = JsonSerializer.Deserialize<BankStorageData>(json, _jsonOptions);
            return loaded ?? new BankStorageData();
        }
        catch (Exception ex) when (ex is IOException or JsonException)
        {
            Console.WriteLine($"Warning: Could not load saved data ({ex.Message}). Starting with empty storage.");
            return new BankStorageData();
        }
    }

    public void SaveData()
    {
        try
        {
            string? directory = Path.GetDirectoryName(_dataFilePath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            string json = JsonSerializer.Serialize(_storage, _jsonOptions);
            File.WriteAllText(_dataFilePath, json);
        }
        catch (IOException ex)
        {
            throw new IOException($"Failed to save bank data to '{_dataFilePath}': {ex.Message}", ex);
        }
    }
}
