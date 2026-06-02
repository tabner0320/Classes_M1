namespace Classes_M1;

public interface IBankAccount
{
    int AccountNumber { get; }
    string CustomerId { get; }
    double Balance { get; }
    string AccountType { get; set; }
    double InterestRate { get; }

    // Task 4 additions
    IReadOnlyList<Transaction> Transactions { get; }

    void Deposit(double amount);
    bool Withdraw(double amount);
    bool Transfer(BankAccount target, double amount);
    void ApplyInterest();
    string DisplayAccountInfo();

    // Task 4 additions
    void AddTransaction(Transaction transaction);
    List<Transaction> GetAllTransactions();
}