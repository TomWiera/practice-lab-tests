using System.Globalization;

namespace PracticeLab.Testing.Core.TestData.Generators;

public static class Nip
{
    private static readonly int[] Weights = [6, 5, 7, 2, 3, 4, 5, 6, 7];

    public static string Generate(Random random)
    {
        ArgumentNullException.ThrowIfNull(random);

        while (true)
        {
            var body = random.Next(101, 1000).ToString(CultureInfo.InvariantCulture)
                + random.Next(0, 1_000_000).ToString("000000", CultureInfo.InvariantCulture);
            var checkDigit = Checksum(body);
            if (checkDigit != 10)
            {
                return body + checkDigit;
            }
        }
    }

    public static bool IsValid(string? value)
    {
        var digits = value?.Replace("-", string.Empty, StringComparison.Ordinal);
        return digits is { Length: 10 } && digits.All(char.IsAsciiDigit) && Checksum(digits[..9]) == digits[9] - '0';
    }

    private static int Checksum(string firstNineDigits) =>
        firstNineDigits.Select((digit, index) => (digit - '0') * Weights[index]).Sum() % 11;
}
