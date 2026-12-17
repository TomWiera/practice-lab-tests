using System.Globalization;

namespace PracticeLab.Testing.Core.TestData.Generators;

public static class Pesel
{
    private static readonly int[] Weights = [1, 3, 7, 9, 1, 3, 7, 9, 1, 3];

    public static string Generate(Random random, DateOnly birthDate, Sex sex)
    {
        ArgumentNullException.ThrowIfNull(random);

        var monthOffset = birthDate.Year switch
        {
            >= 1800 and <= 1899 => 80,
            >= 1900 and <= 1999 => 0,
            >= 2000 and <= 2099 => 20,
            >= 2100 and <= 2199 => 40,
            _ => throw new ArgumentOutOfRangeException(nameof(birthDate), birthDate, "PESEL encodes years 1800-2199 only."),
        };

        var serial = random.Next(0, 1000);
        var sexDigit = random.Next(0, 5) * 2 + (sex == Sex.Male ? 1 : 0);

        var body = string.Create(CultureInfo.InvariantCulture, $"{birthDate.Year % 100:00}{birthDate.Month + monthOffset:00}{birthDate.Day:00}{serial:000}{sexDigit}");
        return body + CheckDigit(body);
    }

    public static bool IsValid(string? value) =>
        value is { Length: 11 } && value.All(char.IsAsciiDigit) && CheckDigit(value[..10]) == value[10] - '0';

    private static int CheckDigit(string firstTenDigits)
    {
        var sum = firstTenDigits.Select((digit, index) => (digit - '0') * Weights[index]).Sum();
        return (10 - sum % 10) % 10;
    }
}

public enum Sex
{
    Female,
    Male,
}
