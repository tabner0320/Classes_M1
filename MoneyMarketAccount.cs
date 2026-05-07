using System;

namespace Classes_M1;

public class MoneyMarketAccount : BankAccount
{
    public static double DefaultInterestRate { get; private set; }
    public static double DefaultMinimumBalance { get; private set; }
    public static double DefaultMinimumOpeningBalance { get; private set; }

    public double MinimumBalance { get; set; }
    public double MinimumOpeningBalance { get; set; }

    static MoneyMarketAccount()
    {
        DefaultInterestRate = 0.04;
        DefaultMinimumBalance = 1000;
        DefaultMinimumOpeningBalance = 2000;
    }

    public MoneyMarketAccount(string customerId, double balance = 2000, double minBalance = 1000)
        : base(customerId, balance, "Money Market")
    {
        if (balance < DefaultMinimumOpeningBalance)
            throw new ArgumentException($"Balance must be at least {DefaultMinimumOpeningBalance}");

        MinimumBalance = minBalance;
        MinimumOpeningBalance = DefaultMinimumOpeningBalance;
    }

    public override bool Withdraw(double amount)
    {
        if (amount > 0 && Balance - amount >= MinimumBalance)
        {
            Balance -= amount;
            return true;
        }

        return false;
    }

    public override double InterestRate
    {
        get { return DefaultInterestRate; }
        protected set { DefaultInterestRate = value; }
    }

    public override string DisplayAccountInfo()
    {
        return base.DisplayAccountInfo() +
               $", Minimum Balance: {MinimumBalance}, Minimum Opening Balance: {MinimumOpeningBalance}";
    }
}