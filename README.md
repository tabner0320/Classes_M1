# C# Banking Account Management System

[![.NET CI](https://github.com/tabner0320/Classes_M1/actions/workflows/dotnet.yml/badge.svg)](https://github.com/tabner0320/Classes_M1/actions/workflows/dotnet.yml)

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
- Serialize transaction data with `System.Text.Json`
- Generate account and customer reports
- Automated testing with xUnit
- Continuous Integration with GitHub Actions

## Technologies Used

| Technology | Purpose |
| --- | --- |
| C# | Application programming language |
| .NET 10 | Application framework/runtime |
| xUnit | Automated unit testing |
| System.Text.Json | JSON serialization |
| System.IO | File handling |
| GitHub Actions | Continuous Integration |
| Git | Version control |
| GitHub | Source control, pull requests, and CI |

## Object-Oriented Design

The project demonstrates several core object-oriented programming concepts:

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

The `Classes_M1.Tests` project contains xUnit tests covering important banking rules and calculations, including:

- Deposits and withdrawals
- Insufficient-fund withdrawals
- Transfers between accounts
- Savings withdrawal limits
- Money Market minimum-balance rules
- Overdraft fee calculations
- Compound interest calculations
- Transaction fee calculations
- Account-number validation

Run the automated tests with:

```bash
dotnet test Classes_M1.Tests/Classes_M1.Tests.csproj
```

## Continuous Integration

The project uses GitHub Actions for Continuous Integration.

For pushes and pull requests targeting `main`, the CI workflow automatically:

1. Checks out the repository
2. Sets up .NET 10
3. Restores project dependencies
4. Builds the project in Release configuration
5. Runs the xUnit test suite

Workflow file:

```text
.github/workflows/dotnet.yml
```

The CI badge at the top of this README provides a quick view of the current workflow status.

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

Run the tests:

```bash
dotnet test Classes_M1.Tests/Classes_M1.Tests.csproj
```

## Project Structure

```text
Classes_M1/
├── .github/
│   └── workflows/
│       └── dotnet.yml
├── Classes_M1.Tests/
│   ├── BankingTests.cs
│   └── Classes_M1.Tests.csproj
├── AccountCalculations.cs
├── BankAccount.cs
├── BankCustomer.cs
├── CheckingAccount.cs
├── SavingsAccount.cs
├── MoneyMarketAccount.cs
├── Transaction.cs
├── IBankAccount.cs
├── Program.cs
├── Classes_M1.csproj
├── .gitignore
└── README.md
```

## Skills Demonstrated

`C#` · `.NET 10` · `Object-Oriented Programming` · `Interfaces` · `Inheritance` · `Polymorphism` · `Encapsulation` · `xUnit` · `Unit Testing` · `JSON` · `File I/O` · `GitHub Actions` · `Continuous Integration` · `Git` · `GitHub`

## Development Workflow

This project uses a feature-branch and pull-request workflow. Changes are developed on separate branches, tested through GitHub Actions, reviewed through pull requests, and then merged into `main`.

Generated .NET build directories such as `bin/` and `obj/` are excluded from version control through `.gitignore`.

## Author

**Theophilus M. Abner Jr.**

Software Developer | IT Professional | U.S. Army Veteran