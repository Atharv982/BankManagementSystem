using System.Text.Json.Serialization;

namespace BankManagementSystem.Models;

/// <summary>
/// Represents a single financial transaction (deposit, withdrawal, or transfer).
/// </summary>
public class Transaction
{
    [JsonInclude]
    public string TransactionId { get; private set; } = string.Empty;

    [JsonInclude]
    public int AccountNumber { get; private set; }

    [JsonInclude]
    public string Type { get; private set; } = string.Empty;

    [JsonInclude]
    public decimal Amount { get; private set; }

    [JsonInclude]
    public decimal BalanceAfter { get; private set; }

    [JsonInclude]
    public DateTime Date { get; private set; }

    [JsonInclude]
    public string Description { get; private set; } = string.Empty;

    // Required for System.Text.Json deserialization
    public Transaction() { }

    /// <summary>
    /// Creates a validated transaction entry with a unique ID and timestamp.
    /// </summary>
    public Transaction(
        int accountNumber,
        string type,
        decimal amount,
        decimal balanceAfter,
        string description)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Transaction amount must be greater than zero.", nameof(amount));
        }

        TransactionId = $"TXN-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}";
        AccountNumber = accountNumber;
        Type = type;
        Amount = decimal.Round(amount, 2);
        BalanceAfter = decimal.Round(balanceAfter, 2);
        Date = DateTime.Now;
        Description = description;
    }
}
