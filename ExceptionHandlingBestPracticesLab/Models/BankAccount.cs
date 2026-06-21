namespace ExceptionHandlingBestPracticesLab.Models;

public sealed class BankAccount
{
    public BankAccount(decimal openingBalance)
    {
        if (openingBalance < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(openingBalance), "Opening balance cannot be negative.");
        }

        Balance = openingBalance;
    }

    public decimal Balance { get; private set; }

    public void TransferToBad(BankAccount target, decimal amount)
    {
        ArgumentNullException.ThrowIfNull(target);
        ValidateTransfer(amount);

        // Bad example: the source has already changed when the simulated failure happens.
        Balance -= amount;
        throw new InvalidOperationException("Network failure happened before crediting the target account.");
    }

    public void TransferToSafely(BankAccount target, decimal amount, bool simulateFailure = false)
    {
        ArgumentNullException.ThrowIfNull(target);
        ValidateTransfer(amount);

        // Validate first and restore state if a later step fails.
        var originalSourceBalance = Balance;
        var originalTargetBalance = target.Balance;

        try
        {
            Balance -= amount;

            if (simulateFailure)
            {
                throw new InvalidOperationException("Network failure happened before crediting the target account.");
            }

            target.Balance += amount;
        }
        catch
        {
            Balance = originalSourceBalance;
            target.Balance = originalTargetBalance;
            throw;
        }
    }

    private void ValidateTransfer(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Transfer amount must be positive.");
        }

        if (amount > Balance)
        {
            throw new InvalidOperationException("Insufficient funds.");
        }
    }
}
