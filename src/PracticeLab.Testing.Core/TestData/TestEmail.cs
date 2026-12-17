using System.Globalization;
using System.Text;

namespace PracticeLab.Testing.Core.TestData;

public static class TestEmail
{
    public const string Domain = "example.com";

    public static string For(string firstName, string lastName, string uniqueSuffix) =>
        $"{Ascii(firstName)}.{Ascii(lastName)}.{uniqueSuffix}@{Domain}";

    private static string Ascii(string value)
    {
        var normalized = value.Replace("ł", "l", StringComparison.Ordinal)
            .Replace("Ł", "L", StringComparison.Ordinal)
            .Normalize(NormalizationForm.FormD);

        return new string(normalized
            .Where(c => char.IsAsciiLetterOrDigit(c))
            .ToArray())
            .ToLower(CultureInfo.InvariantCulture);
    }
}
