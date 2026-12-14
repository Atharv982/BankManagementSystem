using System.Text.Json.Serialization;

namespace BankManagementSystem.Models;

/// <summary>
/// Represents a customer's bank account with encapsulated balance operations.
/// </summary>
public class BankAccount
{
    [JsonInclude]
    public int AccountNumber { get; private set; }

    [JsonInclude]
    public string CustomerName { get; private set; } = string.Empty;

    [JsonInclude]
    public string PhoneNumber { get; private set; } = string.Empty;

    [JsonInclude]
    public AccountType AccountType { get; private set; }

    // Balance can only be changed through validated Deposit/Withdraw methods
    [JsonInclude]
    public decimal Balance { get; private set; }

    [JsonInclude]
    public DateTime CreatedAt { get; private set; }

    // Required for System.Text.Json deserialization
    public BankAccount() { }

    /// <summary>
    /// Initializes a new bank account after validating customer inputs.
    /// </summary>
    public BankAccount(
        int accountNumber,
        string customerName,
        string phoneNumber,
        AccountType accountType,
        decimal initialDeposit)
    {
        if (string.IsNullOrWhiteSpace(customerName))
        {
            throw new ArgumentException("Customer name cannot be empty.", nameof(customerName));
        }

        if (string.IsNullOrWhiteSpace(phoneNumber) || phoneNumber.Trim().Length < 10)
        {
            throw new ArgumentException("Phone number must contain at least 10 digits.", nameof(phoneNumber));
        }

        if (initialDeposit < 0)
        {
            throw new ArgumentException("Initial deposit cannot be negative.", nameof(initialDeposit));
        }

        AccountNumber = accountNumber;
        CustomerName = customerName.Trim();
        PhoneNumber = phoneNumber.Trim();
        AccountType = accountType;
        Balance = decimal.Round(initialDeposit, 2);
        CreatedAt = DateTime.Now;
    }

    /// <summary>
    /// Deposits a positive amount into the account and returns the updated balance.
    /// </summary>
    public decimal Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Deposit amount must be greater than zero.", nameof(amount));
        }

        Balance = decimal.Round(Balance + amount, 2);
        return Balance;
    }

    /// <summary>
    /// Withdraws a positive amount after verifying sufficient funds.
    /// </summary>
    public decimal Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Withdrawal amount must be greater than zero.", nameof(amount));
        }

        if (amount > Balance)
        {
            throw new InvalidOperationException(
                $"Insufficient balance. Available balance is Rs. {Balance:N2}.");
        }

        Balance = decimal.Round(Balance - amount, 2);
        return Balance;
    }
}
