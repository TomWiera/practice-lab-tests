namespace PracticeLab.Testing.Core.Application;

public sealed record TicketPromoCase(
    string Name,
    IReadOnlyList<string> Seats,
    string Typed,
    PromoCode? Accepted,
    string Message,
    DateTimeOffset? Now = null)
{
    public static IReadOnlyList<TicketPromoCase> All { get; } =
    [
        new("EARLYBIRD typed in lower case", ["J1"], " earlybird ", PromoCode.EarlyBird, UiText.TicketRush.PromoApplied("EARLYBIRD")),
        new("EARLYBIRD after it ends", ["J1"], "EARLYBIRD", null, UiText.TicketRush.EarlyBirdExpired, TicketRushVenue.EarlyBirdEnds.AddDays(4)),
        new("EARLYBIRD just before it ends", ["J1"], "EARLYBIRD", PromoCode.EarlyBird, UiText.TicketRush.PromoApplied("EARLYBIRD"), TicketRushVenue.EarlyBirdEnds.AddSeconds(-30)),
        new("TESTER below its minimum", ["J1"], "TESTER", null, UiText.TicketRush.TesterMinimum),
        new("TESTER above its minimum", ["C7"], "TESTER", PromoCode.Tester, UiText.TicketRush.PromoApplied("TESTER")),
        new("TESTER against a bigger group discount", ["J1", "J2", "J3", "J4"], "TESTER", PromoCode.Tester, $"{UiText.TicketRush.PromoApplied("TESTER")} {UiText.TicketRush.GroupIsBetter}"),
        new("EARLYBIRD against a smaller group discount", ["J1", "J2", "J3", "J4"], "EARLYBIRD", PromoCode.EarlyBird, UiText.TicketRush.PromoApplied("EARLYBIRD")),
        new("unknown code", ["C7"], "FREETICKETS", null, UiText.TicketRush.UnknownCode),
    ];

    public string Code => Typed.Trim().ToUpperInvariant();

    public override string ToString() => Name;
}
