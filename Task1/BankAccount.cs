using System;

public class BankAccount
{
    private string accountNumber;
    private double balance;

    // Read-only property (Only Get)
    public string AccountNumber
    {
        get { return accountNumber; }
    }

    // Balance property with private set and validation
    public double Balance
    {
        get { return balance; }
        private set
        {
            if (value <= 0)
            {
                throw new Exception("Balance cannot be zero or negative.");
            }
            balance = value;
        }
    }

    // Constructor to set account number and initial balance
    public BankAccount(string acctNumber, double initialBalance)
    {
        accountNumber = acctNumber;

        if (initialBalance <= 0)
        {
            throw new Exception("Initial balance must be greater than 0.");
        }

        balance = initialBalance;
    }

    // Deposit Method
    public void Deposit(double amount)
    {
        if (amount <= 0)
        {
            throw new Exception("Deposit amount must be greater than 0.");
        }

        balance += amount;
        Console.WriteLine($"Deposited: {amount}");
    }

    // Withdraw Method
    public void Withdraw(double amount)
    {
        if (amount <= 0)
        {
            throw new Exception("Withdraw amount must be greater than 0.");
        }

        if (amount > balance)
        {
            throw new Exception("Insufficient balance.");
        }

        balance -= amount;
        Console.WriteLine($"Withdrawn: {amount}");
    }
}
