namespace Classes_M1;

public class Transaction
{
    public Guid TransactionId { get; } = Guid.NewGuid();
    public DateOnly TransactionDate { get; set; }
    public TimeOnly TransactionTime { get; set; }
    public double PriorBalance { get; set; }
    public double TransactionAmount { get; set; }
    public int SourceAccount { get; set; }
    public int TargetAccount { get; set; }
    public string TransactionType { get; set; } = "";
    public string Description { get; set; } = "";

    public Transaction(
        DateOnly transactionDate,
        TimeOnly transactionTime,
        double priorBalance,
        double transactionAmount,
        int sourceAccount,
        int targetAccount,
        string transactionType,
        string description)
    {
        TransactionDate = transactionDate;
        TransactionTime = transactionTime;
        PriorBalance = priorBalance;
        TransactionAmount = transactionAmount;
        SourceAccount = sourceAccount;
        TargetAccount = targetAccount;
        TransactionType = transactionType;
        Description = description;
    }

    public string ReturnTransaction()
    {
        return $"Transaction ID: {TransactionId}, " +
               $"Type: {TransactionType}, " +
               $"Date: {TransactionDate}, " +
               $"Time: {TransactionTime}, " +
               $"Prior Balance: {PriorBalance:C}, " +
               $"Amount: {TransactionAmount:C}, " +
               $"Source Account: {SourceAccount}, " +
               $"Target Account: {TargetAccount}, " +
               $"Description: {Description}";
    }
}