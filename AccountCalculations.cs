namespace Classes_M1;

public static class AccountCalculations
{
    public static double CalculateOverdraftFee(double overdrawnAmount, double penaltyRate, double maxFee)
    {
        double fee = overdrawnAmount * penaltyRate;

        if (fee > maxFee)
        {
            fee = maxFee;
        }

        return fee;
    }

    public static double CalculateCompoundInterest(double principal, double rate, double years)
    {
        return principal * Math.Pow(1 + rate, years) - principal;
    }

    public static double CalculateTransactionFee(double amount, double rate, double maxFee)
    {
        double fee = amount * rate;
        return Math.Min(fee, maxFee);
    }

    public static bool ValidateAccountNumber(int accountNumber)
    {
        return accountNumber.ToString().Length == 8;
    }
}