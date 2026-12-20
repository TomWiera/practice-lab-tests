using System.Globalization;

namespace PracticeLab.Testing.Core.Application;

public enum SeatSection
{
    Front,
    Stalls,
    Balcony,
}

public sealed record VenueSection(SeatSection Id, string Name, string Rows, int SeatsPerRow, int BasePrice);

public static class TicketRushVenue
{
    public const int SeatCount = 148;
    public const int MaxTickets = 6;
    public const double HighDemandOccupancy = 0.7;
    public const string EventSummary = "Night of Testing — Live";
    public const string EventStart = "20271120T190000Z";
    public const string EventEnd = "20271120T220000Z";

    public static readonly DateTimeOffset EarlyBirdEnds = new(2027, 10, 21, 19, 0, 0, TimeSpan.Zero);

    public static readonly VenueSection Front = new(SeatSection.Front, "Front stalls", "ABC", 14, 289);
    public static readonly VenueSection Stalls = new(SeatSection.Stalls, "Stalls", "DEFGH", 14, 199);
    public static readonly VenueSection Balcony = new(SeatSection.Balcony, "Balcony", "JKL", 12, 129);

    public static IReadOnlyList<VenueSection> Sections { get; } = [Front, Stalls, Balcony];

    public static VenueSection SectionOf(string seatId)
    {
        ArgumentException.ThrowIfNullOrEmpty(seatId);
        return Sections.Single(section => section.Rows.Contains(seatId[0], StringComparison.Ordinal));
    }

    public static string SeatLabel(string seatId)
    {
        ArgumentException.ThrowIfNullOrEmpty(seatId);
        return $"Row {seatId[0]}, seat {int.Parse(seatId.AsSpan(1), CultureInfo.InvariantCulture)}";
    }
}

public static class SeatState
{
    public const string Free = "free";
    public const string Mine = "mine";
    public const string Pending = "pending";
    public const string Sold = "sold";
    public const string OtherTab = "other";
}
