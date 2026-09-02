static class SavingsAccount
{
    public static float InterestRate(decimal balance)
    {
        if(balance < 0)
        {
            return (float)3.213;
        }
        else if(balance < 1000)
        {
            return (float)0.5;
        }
        else if(balance < 5000)
        {
            return (float)1.621;
        }
        else
        {
            return (float)2.475;
        }
    }

    public static decimal Interest(decimal balance)
    {
        float interestRateApplied = InterestRate(balance);
        return balance * (decimal)interestRateApplied / 100m;
    }

    public static decimal AnnualBalanceUpdate(decimal balance)
    {
        decimal interestAccrued = balance + Interest(balance);
        return interestAccrued;
    }

    public static int YearsBeforeDesiredBalance(decimal balance, decimal targetBalance)
    {
        int years = 0;
        while (balance < targetBalance)
        {
            balance = AnnualBalanceUpdate(balance);
            years++;
        }
        return years;
    }
}