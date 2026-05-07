namespace Classes_M1;

public class CustomerReportGenerator : IMonthlyReportGenerator, IQuarterlyReportGenerator, IYearlyReportGenerator
{
    private readonly IBankCustomer _customer;

    public CustomerReportGenerator(IBankCustomer customer)
    {
        _customer = customer;
    }

    public void GenerateMonthlyReport()
    {
        Console.WriteLine($"Monthly report for {_customer.ReturnFullName()}");
    }

    public void GenerateCurrentMonthToDateReport()
    {
        Console.WriteLine($"Current month report for {_customer.ReturnFullName()}");
    }

    public void GeneratePrevious30DayReport()
    {
        Console.WriteLine($"Last 30 days report for {_customer.ReturnFullName()}");
    }

    public void GenerateQuarterlyReport()
    {
        Console.WriteLine($"Quarterly report for {_customer.ReturnFullName()}");
    }

    public void GeneratePreviousYearReport()
    {
        Console.WriteLine($"Previous year report for {_customer.ReturnFullName()}");
    }

    public void GenerateCurrentYearToDateReport()
    {
        Console.WriteLine($"Year-to-date report for {_customer.ReturnFullName()}");
    }

    public void GenerateLast365DaysReport()
    {
        Console.WriteLine($"365 days report for {_customer.ReturnFullName()}");
    }
}