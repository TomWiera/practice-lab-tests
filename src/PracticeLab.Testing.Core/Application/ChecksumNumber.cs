using PracticeLab.Testing.Core.TestData;

namespace PracticeLab.Testing.Core.Application;

public enum ChecksumNumber
{
    Pesel,
    Nip,
    Regon,
}

public static class ChecksumNumbers
{
    public static string ValidatorPlaceholder(ChecksumNumber kind) => kind switch
    {
        ChecksumNumber.Pesel => "e.g. 85010112345",
        ChecksumNumber.Nip => "e.g. 1234567890",
        ChecksumNumber.Regon => "e.g. 123456789",
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null),
    };

    public static string ValidMessage(ChecksumNumber kind) => kind switch
    {
        ChecksumNumber.Pesel => UiText.Validators.ValidPesel,
        ChecksumNumber.Nip => UiText.Validators.ValidNip,
        ChecksumNumber.Regon => UiText.Validators.ValidRegon,
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null),
    };

    public static string Generate(this TestDataFactory data, ChecksumNumber kind)
    {
        ArgumentNullException.ThrowIfNull(data);
        return kind switch
        {
            ChecksumNumber.Pesel => data.Pesel(),
            ChecksumNumber.Nip => data.Nip(),
            ChecksumNumber.Regon => data.Regon(),
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null),
        };
    }

    public static string WithCorruptedCheckDigit(string number)
    {
        ArgumentException.ThrowIfNullOrEmpty(number);
        var last = number[^1] - '0';
        return number[..^1] + (char)('0' + (last + 1) % 10);
    }
}
