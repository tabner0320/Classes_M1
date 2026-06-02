using System;
using System.IO;

namespace Classes_M1;

public class BankAccount : IBankAccount
{
    private static int s_nextAccountNumber;
    private readonly List<Transaction> _transactions;

    public static double OverdraftRate { get; private set; }
    public static double MaxOverdraftFee { get; private set; }

    public int AccountNumber { get; }
    public string CustomerId { get; }
    public double Balance { get; protected set; } = 0;
    public string AccountType { get; set; } = "Checking";

    public virtual double InterestRate { get; protected set; }

    public IReadOnlyList<Transaction> Transactions => _transactions.AsReadOnly();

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
        _transactions = new List<Transaction>();
    }

    public BankAccount(string customerIdNumber, double balance = 200, string accountType = "Checking")
    {
        AccountNumber = s_nextAccountNumber++;
        CustomerId = customerIdNumber;
        Balance = balance;
        AccountType = accountType;
        _transactions = new List<Transaction>();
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

    public void AddTransaction(Transaction transaction)
    {
        _transactions.Add(transaction);
    }

    public List<Transaction> GetAllTransactions()
    {
        return _transactions;
    }

    public virtual string DisplayAccountInfo()
    {
        return $"Account #: {AccountNumber}, Balance: {Balance:C}, Type: {AccountType}, Interest Rate: {InterestRate:P}, Customer ID: {CustomerId}";
    }
}