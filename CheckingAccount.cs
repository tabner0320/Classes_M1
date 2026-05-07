using System;

namespace Classes_M1;

public class CheckingAccount : BankAccount
{
    public static double DefaultOverdraftLimit { get; private set; }
    public static double DefaultInterestRate { get; private set; }

    public double OverdraftLimit { get; set; }

    static CheckingAccount()
    {
        DefaultOverdraftLimit = 500;
        DefaultInterestRate = 0.0;
    }

    public CheckingAccount(string customerId, double balance = 200, double overdraftLimit = 500)
        : base(customerId, balance, "Checking")
    {
        OverdraftLimit = overdraftLimit;
    }

    public override bool Withdraw(double amount)
    {
        if (amount > 0 && Balance + OverdraftLimit >= amount)
        {
            Balance -= amount;

            if (Balance < 0)
            {
                double fee = AccountCalculations.CalculateOverdraftFee(
                    Math.Abs(Balance),
                    BankAccount.OverdraftRate,
                    BankAccount.MaxOverdraftFee
                );

                Balance -= fee;
                Console.WriteLine($"Overdraft fee of ${fee} applied.");
            }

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
        return base.DisplayAccountInfo() + $", Overdraft Limit: {OverdraftLimit}";
    }
}