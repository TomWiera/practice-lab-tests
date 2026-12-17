namespace PracticeLab.Testing.Core.Application;

public static class LoanCalculator
{
    public const double AnnualInterestRate = 0.089;

    public static decimal MonthlyPayment(int amount, int months) =>
        RoundToCents(UnroundedPayment(amount, months));

    public static decimal TotalCost(int amount, int months) =>
        RoundToCents(UnroundedPayment(amount, months) * months);

    private static double UnroundedPayment(int amount, int months)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(months);

        const double monthlyRate = AnnualInterestRate / 12;
        var growth = Math.Pow(1 + monthlyRate, months);
        return amount * monthlyRate * growth / (growth - 1);
    }

    private static decimal RoundToCents(double value) =>
        Math.Round((decimal)value, 2, MidpointRounding.AwayFromZero);
}
