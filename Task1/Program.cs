using System;

class Program
{
    static void Main(string[] args)
    {
        BankAccount account = new BankAccount("ACC12345", 1000);

        Console.WriteLine("Account Number: " + account.AccountNumber);

        account.Deposit(500);
        account.Withdraw(300);

        Console.WriteLine("Remaining Balance: " + account.Balance);
    }
}
