using System.Globalization;

namespace PracticeLab.Testing.Core.Application;

public static class Money
{
    public static string Format(decimal amount) =>
        amount.ToString("0.00", CultureInfo.InvariantCulture) + " zł";

    public static decimal Parse(string displayed)
    {
        ArgumentNullException.ThrowIfNull(displayed);
        var digits = new string(displayed.Where(c => char.IsAsciiDigit(c) || c == '.').ToArray());
        return decimal.Parse(digits, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture);
    }
}
