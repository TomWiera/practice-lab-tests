using System.Globalization;

namespace PracticeLab.Testing.Core.Application;

public sealed record TicketRushHooks
{
    public static TicketRushHooks Quiet { get; } = new();

    public int Seed { get; init; } = 2027;

    public bool Rivals { get; init; }

    public TimeSpan? RivalEvery { get; init; }

    public TimeSpan Latency { get; init; } = TimeSpan.FromMilliseconds(100);

    public double FailRate { get; init; }

    public int Failures { get; init; }

    public IReadOnlyList<string> Race { get; init; } = [];

    public TimeSpan? Hold { get; init; }

    public double Occupancy { get; init; }

    public DateTimeOffset? Now { get; init; }

    public string ToQuery()
    {
        var parts = new List<string>
        {
            $"seed={Seed}",
            $"rivals={(Rivals ? "on" : "off")}",
            $"latency={(int)Latency.TotalMilliseconds}",
            $"failRate={Format(FailRate)}",
            $"occupancy={Format(Occupancy)}",
        };

        if (RivalEvery is { } every)
        {
            parts.Add($"rivalEvery={(int)every.TotalMilliseconds}");
        }

        if (Failures > 0)
        {
            parts.Add($"failures={Failures}");
        }

        if (Race.Count > 0)
        {
            parts.Add($"race={string.Join(',', Race)}");
        }

        if (Hold is { } hold)
        {
            parts.Add($"hold={(int)hold.TotalSeconds}");
        }

        if (Now is { } now)
        {
            parts.Add($"now={Uri.EscapeDataString(now.UtcDateTime.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture))}");
        }

        return string.Join('&', parts);
    }

    private static string Format(double value) => value.ToString("0.##", CultureInfo.InvariantCulture);
}
