using System.Globalization;

namespace PracticeLab.Testing.Core.TestData.Generators;

public static class Regon
{
    private static readonly int[] Weights = [8, 9, 2, 3, 4, 5, 6, 7];

    public static string Generate(Random random)
    {
        ArgumentNullException.ThrowIfNull(random);

        var body = random.Next(10_000_000, 100_000_000).ToString(CultureInfo.InvariantCulture);
        return body + Checksum(body);
    }

    public static bool IsValid(string? value) =>
        value is { Length: 9 } && value.All(char.IsAsciiDigit) && Checksum(value[..8]) == value[8] - '0';

    private static int Checksum(string firstEightDigits) =>
        firstEightDigits.Select((digit, index) => (digit - '0') * Weights[index]).Sum() % 11 % 10;
}
