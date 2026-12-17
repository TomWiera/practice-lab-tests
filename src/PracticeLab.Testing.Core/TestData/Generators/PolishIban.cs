using System.Globalization;
using System.Numerics;

namespace PracticeLab.Testing.Core.TestData.Generators;

public static class PolishIban
{
    private const string CountryDigits = "2521";

    public static string Generate(Random random)
    {
        ArgumentNullException.ThrowIfNull(random);

        var bban = string.Concat(Enumerable.Range(0, 24).Select(_ => random.Next(0, 10).ToString(CultureInfo.InvariantCulture)));
        var checkDigits = 98 - Mod97(bban + CountryDigits + "00");
        return string.Create(CultureInfo.InvariantCulture, $"PL{checkDigits:00}{bban}");
    }

    public static bool IsValid(string? value)
    {
        var compact = value?.Replace(" ", string.Empty, StringComparison.Ordinal);
        if (compact is not { Length: 28 } || !compact.StartsWith("PL", StringComparison.Ordinal) || !compact[2..].All(char.IsAsciiDigit))
        {
            return false;
        }

        return Mod97(compact[4..] + CountryDigits + compact[2..4]) == 1;
    }

    private static int Mod97(string digits) =>
        (int)(BigInteger.Parse(digits, CultureInfo.InvariantCulture) % 97);
}
