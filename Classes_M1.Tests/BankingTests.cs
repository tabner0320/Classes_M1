using Classes_M1;
using Xunit;

namespace Classes_M1.Tests;

public class BankAccountTests
{
    [Fact]
    public void Deposit_IncreasesBalance()
    {
        Directory.CreateDirectory("Data");
        var account = new BankAccount("C001", 200);
        account.Deposit(100);
        Assert.Equal(300, account.Balance);
    }

    [Fact]
    public void Withdraw_WithAvailableFunds_DecreasesBalance()
    {
        Directory.CreateDirectory("Data");
        var account = new BankAccount("C001", 500);
        Assert.True(account.Withdraw(125));
        Assert.Equal(375, account.Balance);
    }

    [Fact]
    public void Withdraw_WithInsufficientFunds_ReturnsFalse()
    {
        var account = new BankAccount("C001", 100);
        Assert.False(account.Withdraw(150));
        Assert.Equal(100, account.Balance);
    }

    [Fact]
    public void Transfer_MovesMoneyBetweenAccounts()
    {
        Directory.CreateDirectory("Data");
        var source = new BankAccount("C001", 500);
        var target = new BankAccount("C002", 200);
        Assert.True(source.Transfer(target, 100));
        Assert.Equal(400, source.Balance);
        Assert.Equal(300, target.Balance);
    }

    [Fact]
    public void SavingsAccount_StopsWithdrawalsAtConfiguredLimit()
    {
        var account = new SavingsAccount("C001", 1000, 2);
        Assert.True(account.Withdraw(50));
        Assert.True(account.Withdraw(50));
        Assert.False(account.Withdraw(50));
    }

    [Fact]
    public void MoneyMarketAccount_EnforcesMinimumBalance()
    {
        var account = new MoneyMarketAccount("C001", 2500, 1000);
        Assert.False(account.Withdraw(1600));
        Assert.True(account.Withdraw(1500));
        Assert.Equal(1000, account.Balance);
    }
}

public class AccountCalculationsTests
{
    [Fact]
    public void CalculateOverdraftFee_RespectsMaximumFee()
    {
        Assert.Equal(10, AccountCalculations.CalculateOverdraftFee(500, 0.05, 10));
    }

    [Fact]
    public void CalculateCompoundInterest_ReturnsExpectedInterest()
    {
        Assert.Equal(210, AccountCalculations.CalculateCompoundInterest(1000, 0.10, 2), 5);
    }

    [Fact]
    public void CalculateTransactionFee_RespectsMaximumFee()
    {
        Assert.Equal(5, AccountCalculations.CalculateTransactionFee(1000, 0.01, 5));
    }

    [Theory]
    [InlineData(12345678, true)]
    [InlineData(1234567, false)]
    public void ValidateAccountNumber_ReturnsExpectedResult(int number, bool expected)
    {
        Assert.Equal(expected, AccountCalculations.ValidateAccountNumber(number));
    }
}
