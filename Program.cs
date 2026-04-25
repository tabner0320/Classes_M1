Console.WriteLine("Creating customers...");

BankCustomer customer1 = new BankCustomer("Tim", "Shao");
BankCustomer customer2 = new BankCustomer("Lisa", "Shao");

Console.WriteLine(customer1.DisplayCustomerInfo());

Console.WriteLine("\nCreating accounts...");

BankAccount account1 = new BankAccount(customer1.CustomerId);
BankAccount account2 = new BankAccount(customer2.CustomerId, 1500, "Checking");

account1.Deposit(500);
account2.Withdraw(200);
account2.Transfer(account1, 300);

Console.WriteLine(account1.DisplayAccountInfo());

Console.WriteLine("\nExtension methods:");
Console.WriteLine(customer1.GreetCustomer());
Console.WriteLine(account2.CanWithdraw(2000));