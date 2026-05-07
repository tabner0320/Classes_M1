namespace Classes_M1;

public class AccountReportGenerator : IMonthlyReportGenerator, IQuarterlyReportGenerator, IYearlyReportGenerator
{
    private readonly IBankAccount _account;

    public AccountReportGenerator(IBankAccount account)
    {
        _account = account;
    }

    public void GenerateMonthlyReport()
    {
        Console.WriteLine($"Monthly report for {_account.AccountType} #{_account.AccountNumber}");
    }

    public void GenerateCurrentMonthToDateReport()
    {
        Console.WriteLine($"Current month report for {_account.AccountType} #{_account.AccountNumber}");
    }

    public void GeneratePrevious30DayReport()
    {
        Console.WriteLine($"Last 30 days report for {_account.AccountType} #{_account.AccountNumber}");
    }

    public void GenerateQuarterlyReport()
    {
        Console.WriteLine($"Quarterly report for {_account.AccountType} #{_account.AccountNumber}");
    }

    public void GeneratePreviousYearReport()
    {
        Console.WriteLine($"Previous year report for {_account.AccountType} #{_account.AccountNumber}");
    }

    public void GenerateCurrentYearToDateReport()
    {
        Console.WriteLine($"Year-to-date report for {_account.AccountType} #{_account.AccountNumber}");
    }

    public void GenerateLast365DaysReport()
    {
        Console.WriteLine($"365 days report for {_account.AccountType} #{_account.AccountNumber}");
    }
}