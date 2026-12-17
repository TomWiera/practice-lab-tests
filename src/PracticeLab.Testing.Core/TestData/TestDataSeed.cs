using System.Globalization;
using System.Security.Cryptography;

namespace PracticeLab.Testing.Core.TestData;

public sealed class TestDataSeed
{
    public const string EnvironmentVariable = "PRACTICELAB_SEED";

    public TestDataSeed()
    {
        var configured = Environment.GetEnvironmentVariable(EnvironmentVariable);
        Value = int.TryParse(configured, NumberStyles.Integer, CultureInfo.InvariantCulture, out var seed)
            ? seed
            : RandomNumberGenerator.GetInt32(1, int.MaxValue);
        Random = new Random(Value);
    }

    public int Value { get; }

    public Random Random { get; }
}
