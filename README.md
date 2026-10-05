# C# Banking Account Management System

A C#/.NET 10 console application that demonstrates object-oriented programming through a simulated banking system. The project models multiple account types, banking transactions, interest and fee calculations, customer data, reporting, file handling, JSON serialization, automated testing, and Continuous Integration.

## Features

- Create and manage bank customers and accounts
- Checking, Savings, and Money Market account types
- Deposit and withdraw funds
- Transfer money between accounts
- Apply account interest
- Calculate overdraft and transaction fees
- Enforce account-specific withdrawal and minimum-balance rules
- Track transaction history
- Write transaction information to files
- Serialize transaction data with System.Text.Json
- Generate account and customer reports
- Automated xUnit tests
- GitHub Actions Continuous Integration

## Technologies Used

| Technology | Purpose |
| --- | --- |
| C# | Application programming language |
| .NET 10 | Application framework/runtime |
| xUnit | Automated unit testing |
| System.Text.Json | JSON serialization |
| System.IO | File handling |
| GitHub Actions | Continuous Integration |
| Git / GitHub | Version control and collaboration |

## Object-Oriented Design

The project demonstrates several core OOP concepts:

- **Interfaces** through `IBankAccount`, `IBankCustomer`, and reporting interfaces
- **Inheritance** through specialized account classes derived from `BankAccount`
- **Polymorphism** through overridden withdrawal, interest-rate, and display behavior
- **Encapsulation** through account properties and banking methods
- **Separation of concerns** through account, customer, calculation, transaction, and reporting classes

## Account Types

### Checking Account
Supports withdrawals with an overdraft limit and applies an overdraft fee when the balance becomes negative.

### Savings Account
Uses an interest rate, minimum opening balance, and monthly withdrawal limit.

### Money Market Account
Uses a higher interest rate while enforcing minimum opening and remaining balance requirements.

## Automated Testing

The `Classes_M1.Tests` project contains xUnit tests for core banking rules including:

- Regular deposits and withdrawals
- Invalid withdrawals
- Transfers between accounts
- Savings withdrawal limits
- Money Market minimum-balance rules
- Overdraft fee calculations
- Compound interest calculations
- Transaction fee calculations
- Account-number validation

Run the tests with:

```bash
dotnet test Classes_M1.Tests/Classes_M1.Tests.csproj
```

## Continuous Integration

GitHub Actions automatically restores dependencies, builds the project in Release configuration, and runs the xUnit test suite for pushes and pull requests targeting `main`.

Workflow:

```text
.github/workflows/dotnet.yml
```

## Run the Application

Clone the repository:

```bash
git clone https://github.com/tabner0320/Classes_M1.git
cd Classes_M1
```

Run the application:

```bash
dotnet run
```

## Project Structure

```text
Classes_M1/
├── .github/workflows/dotnet.yml
├── Classes_M1.Tests/
├── AccountCalculations.cs
├── BankAccount.cs
├── BankCustomer.cs
├── CheckingAccount.cs
├── SavingsAccount.cs
├── MoneyMarketAccount.cs
├── Transaction.cs
├── IBankAccount.cs
├── reporting interfaces and generators
├── Program.cs
├── Classes_M1.csproj
└── README.md
```

## Skills Demonstrated

`C#` · `.NET 10` · `Object-Oriented Programming` · `Interfaces` · `Inheritance` · `Polymorphism` · `xUnit` · `Unit Testing` · `JSON` · `File I/O` · `GitHub Actions` · `Continuous Integration` · `Git` · `GitHub`

## Author

**Theophilus M. Abner Jr.**

Software Developer | IT Professional | U.S. Army Veteran
