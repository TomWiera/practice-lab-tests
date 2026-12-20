using Bogus;
using PracticeLab.Testing.Core.TestData.Builders;
using PracticeLab.Testing.Core.TestData.Generators;
using PracticeLab.Testing.Core.TestData.Models;

namespace PracticeLab.Testing.Core.TestData;

public sealed class TestDataFactory
{
    private readonly TestDataSeed _seed;
    private readonly Faker _faker;

    public TestDataFactory(TestDataSeed seed)
    {
        ArgumentNullException.ThrowIfNull(seed);
        _seed = seed;
        _faker = new Faker("pl") { Random = new Randomizer(seed.Value) };
        UniqueSuffix = _faker.Random.AlphaNumeric(8).ToLowerInvariant();
    }

    public string UniqueSuffix { get; }

    public Random Random => _seed.Random;

    public LoanApplicationBuilder LoanApplication() => new(_faker, _seed.Random, UniqueSuffix);

    public CrmContact Contact(ContactStatus status = ContactStatus.Lead)
    {
        var firstName = _faker.Name.FirstName();
        var lastName = _faker.Name.LastName();
        return new CrmContact(
            $"{firstName} {lastName} {UniqueSuffix}",
            TestEmail.For(firstName, lastName, UniqueSuffix),
            _faker.Company.CompanyName(),
            "+48" + _faker.Random.ReplaceNumbers("#########"),
            status,
            _faker.Random.Int(1, 50) * 1_000);
    }

    public BookingRequest Booking(int daysAhead = 7, int guests = 2)
    {
        var firstName = _faker.Name.FirstName();
        var lastName = _faker.Name.LastName();
        return new BookingRequest(
            $"{firstName} {lastName}",
            TestEmail.For(firstName, lastName, UniqueSuffix),
            DateOnly.FromDateTime(DateTime.UtcNow).AddDays(daysAhead),
            guests);
    }

    public CheckoutDetails Checkout()
    {
        var firstName = _faker.Name.FirstName();
        var lastName = _faker.Name.LastName();
        return new CheckoutDetails(
            $"{firstName} {lastName}",
            TestEmail.For(firstName, lastName, UniqueSuffix),
            _faker.Address.FullAddress(),
            TestPaymentCard.Number,
            TestPaymentCard.Expiry,
            TestPaymentCard.Cvv);
    }

    public IssueDraft Issue(IssuePriority priority = IssuePriority.High) =>
        new($"{_faker.Hacker.Verb()} {_faker.Hacker.Noun()} fails on save {UniqueSuffix}", "Reporting", priority);

    public TicketBuyer TicketBuyer(IReadOnlyCollection<string> seatIds)
    {
        ArgumentNullException.ThrowIfNull(seatIds);
        var names = new Dictionary<string, string>();
        foreach (var seatId in seatIds)
        {
            string name;
            do
            {
                name = $"{_faker.Name.FirstName()} {_faker.Name.LastName()}";
            }
            while (names.ContainsValue(name));

            names[seatId] = name;
        }

        var firstName = _faker.Name.FirstName();
        var lastName = _faker.Name.LastName();
        return new TicketBuyer(names, TestEmail.For(firstName, lastName, UniqueSuffix), $"{firstName} {lastName}");
    }

    public string Pesel() =>
        Generators.Pesel.Generate(_seed.Random, DateOnly.FromDateTime(_faker.Date.Past(50, DateTime.UtcNow.AddYears(-18))), _faker.PickRandom<Sex>());

    public string Nip() => Generators.Nip.Generate(_seed.Random);

    public string Regon() => Generators.Regon.Generate(_seed.Random);
}

public static class TestPaymentCard
{
    public const string Number = "4242424242424242";
    public const string Expiry = "12/30";
    public const string Cvv = "123";
}
