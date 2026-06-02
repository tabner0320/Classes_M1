using System;
using System.Collections.Generic;
using Classes_M1;

class Program
{
    static void Main()
    {
        Console.WriteLine("Bank Application - demonstrate the use of Collections, HashSets, and Dictionaries.");

        BankCustomer customer1 = new BankCustomer("Remy", "Morris");
        BankCustomer customer2 = new BankCustomer("Ni", "Kang");

        BankAccount remyChecking = new BankAccount(customer1.CustomerId, 1500, "Checking");
        BankAccount niChecking = new BankAccount(customer2.CustomerId, 1000, "Checking");

        customer1.AddAccount(remyChecking);
        customer2.AddAccount(niChecking);

        List<BankCustomer> customers = new List<BankCustomer>
        {
            customer1,
            customer2
        };

        Console.WriteLine("\nCustomers and Accounts:");

        foreach (BankCustomer customer in customers)
        {
            Console.WriteLine($"{customer.ReturnFullName()} has {customer.Accounts.Count} account(s).");
        }

        HashSet<string> uniqueTransactionTypes = new HashSet<string>();

        Dictionary<string, List<string>> monthlyActivity = new Dictionary<string, List<string>>
        {
            { "Deposits", new List<string>() },
            { "Withdrawals", new List<string>() },
            { "Transfers", new List<string>() }
        };

        monthlyActivity["Deposits"].Add("Deposit - $100.00 - Checking");
        monthlyActivity["Withdrawals"].Add("Withdrawal - $25.00 - Checking");
        monthlyActivity["Transfers"].Add("Transfer - $50.00 - Checking to Savings");

        uniqueTransactionTypes.Add("Deposit");
        uniqueTransactionTypes.Add("Withdrawal");
        uniqueTransactionTypes.Add("Transfer");
        uniqueTransactionTypes.Add("Deposit");

        Console.WriteLine("\nMonthly Statement for Ni Kang");

        foreach (var category in monthlyActivity)
        {
            Console.WriteLine($"\n{category.Key}:");

            foreach (string item in category.Value)
            {
                Console.WriteLine(item);
            }
        }

        Console.WriteLine("\nUnique Transaction Types:");

        foreach (string transactionType in uniqueTransactionTypes)
        {
            Console.WriteLine(transactionType);
        }
    }
}