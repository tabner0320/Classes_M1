using System.IO;
using System;
namespace Classes_M1;

public class BankAccount : IBankAccount
{
    private static int s_nextAccountNumber;

    public static double OverdraftRate { get; private set; }
    public static double MaxOverdraftFee { get; private set; }

    public int AccountNumber { get; }
    public string CustomerId { get; }
    public double Balance { get; protected set; } = 0;
    public string AccountType { get; set; } = "Checking";

    // changed from static field to virtual property
    public virtual double InterestRate { get; protected set; }

   static BankAccount()
{
    Random random = new Random();
    s_nextAccountNumber = random.Next(10000000, 20000000);

    OverdraftRate = 0.05;
    MaxOverdraftFee = 10;
}

    public BankAccount(string customerIdNumber)
    {
        AccountNumber = s_nextAccountNumber++;
        CustomerId = customerIdNumber;
    }

    public BankAccount(string customerIdNumber, double balance = 200, string accountType = "Checking")
    {
        AccountNumber = s_nextAccountNumber++;
        CustomerId = customerIdNumber;
        Balance = balance;
        AccountType = accountType;
    }

public void Deposit(double amount)
{
    Balance += amount;

    File.AppendAllText("Data/log.txt",
        $"Deposit: {amount} | New Balance: {Balance} | {DateTime.Now}\n");
}

public virtual bool Withdraw(double amount)
{
    if (amount > 0 && Balance >= amount)
    {
        Balance -= amount;

        File.AppendAllText("Data/log.txt",
            $"Withdraw: {amount} | New Balance: {Balance} | {DateTime.Now}\n");

        return true;
    }

    return false;
}
    public bool Transfer(BankAccount target, double amount)
    {
        if (Withdraw(amount))
        {
            target.Deposit(amount);
            return true;
        }

        return false;
    }

    public void ApplyInterest()
    {
        Balance += Balance * InterestRate;
    }

    // changed to virtual
    public virtual string DisplayAccountInfo()
    {
        return $"Account #: {AccountNumber}, Balance: {Balance:C}, Type: {AccountType}, Interest Rate: {InterestRate:P}, Customer ID: {CustomerId}";
    }
}