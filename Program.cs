using System;
using System.IO;
using System.Text.Json;
using Classes_M1;

class Program
{
    static void Main()
    {
        string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "Data");

        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
        }

        var account = new BankAccount("123");

        // simulate activity
        account.Deposit(100);
        account.Withdraw(25);

        // create object
        var transaction = new
        {
            Type = "Deposit",
            Amount = 100,
            Balance = account.Balance,
            Date = DateTime.Now
        };

        // serialize
        string json = JsonSerializer.Serialize(transaction);

        Console.WriteLine("\nJSON OUTPUT:");
        Console.WriteLine(json);

        // save to file
        string filePath = Path.Combine(folderPath, "transaction.json");
        File.WriteAllText(filePath, json);

        // read from file
        string jsonFromFile = File.ReadAllText(filePath);

        Console.WriteLine("\nREAD FROM FILE:");
        Console.WriteLine(jsonFromFile);
    }
}