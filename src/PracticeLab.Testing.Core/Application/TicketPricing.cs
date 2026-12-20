using System.Globalization;

namespace PracticeLab.Testing.Core.Application;

public enum PromoCode
{
    EarlyBird,
    Tester,
    Once,
}

public enum DiscountKind
{
    None,
    Group,
    Promo,
}

public sealed record TicketQuote(long Subtotal, DiscountKind Discount, long DiscountAmount, long Fee, long Total);

public static class TicketPricing
{
    public const int GroupSize = 4;
    public const long MinimumFee = 400;
    public const long SecureChallengeAbove = 50_000;

    private const long TesterOff = 2_500;
    private const long EuroRateTimes100 = 430;

    public static long PriceOf(string seatId, bool highDemand = false)
    {
        var basePrice = TicketRushVenue.SectionOf(seatId).BasePrice;
        return (highDemand ? (basePrice * 115L + 50) / 100 : basePrice) * 100;
    }

    public static TicketQuote Quote(IReadOnlyCollection<long> prices, PromoCode? promo = null)
    {
        ArgumentNullException.ThrowIfNull(prices);
        var subtotal = prices.Sum();
        var group = prices.Count >= GroupSize ? PercentOf(subtotal, 10) : 0;
        var promoValue = promo switch
        {
            PromoCode.EarlyBird => PercentOf(subtotal, 20),
            PromoCode.Once => PercentOf(subtotal, 15),
            PromoCode.Tester => Math.Min(TesterOff, subtotal),
            _ => 0,
        };

        var (kind, amount) = promo is not null && promoValue >= group
            ? (DiscountKind.Promo, promoValue)
            : group > 0 ? (DiscountKind.Group, group) : (DiscountKind.None, 0L);

        var net = subtotal - amount;
        var fee = prices.Count == 0 ? 0 : Math.Max(MinimumFee, ((net * 35) + 500) / 1000);
        return new TicketQuote(subtotal, kind, amount, fee, net + fee);
    }

    public static long ToEuroCents(long grosze) => FloorDivide((grosze * 100) + 215, EuroRateTimes100);

    public static string Pln(long grosze) => Sign(grosze) + Money.Format(Math.Abs(grosze) / 100m);

    public static string Euro(long cents) =>
        Sign(cents) + "€" + (Math.Abs(cents) / 100m).ToString("0.00", CultureInfo.InvariantCulture);

    public static string EuroFromPln(long grosze) => Euro(ToEuroCents(grosze));

    private static long FloorDivide(long dividend, long divisor) =>
        (dividend / divisor) - (dividend % divisor < 0 ? 1 : 0);

    private static long PercentOf(long amount, int percent) => ((amount * percent) + 50) / 100;

    private static string Sign(long amount) => amount < 0 ? "-" : string.Empty;
}

public enum TicketCurrency
{
    Pln,
    Eur,
}

public sealed record TicketSummary(string Subtotal, string? DiscountLabel, string? Discount, string Fee, string Total)
{
    public static TicketSummary Expected(TicketQuote quote, string? promoCode = null, TicketCurrency currency = TicketCurrency.Pln)
    {
        ArgumentNullException.ThrowIfNull(quote);
        string Show(long grosze) => currency == TicketCurrency.Pln ? TicketPricing.Pln(grosze) : TicketPricing.EuroFromPln(grosze);

        var label = quote.Discount switch
        {
            DiscountKind.Group => UiText.TicketRush.GroupDiscount,
            DiscountKind.Promo => UiText.TicketRush.PromoLine(promoCode ?? throw new ArgumentNullException(nameof(promoCode))),
            _ => null,
        };

        return new TicketSummary(
            Show(quote.Subtotal),
            label,
            quote.Discount == DiscountKind.None ? null : Show(-quote.DiscountAmount),
            Show(quote.Fee),
            Show(quote.Total));
    }
}
