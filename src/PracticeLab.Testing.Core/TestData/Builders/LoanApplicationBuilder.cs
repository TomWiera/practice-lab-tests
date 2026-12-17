using Bogus;
using PracticeLab.Testing.Core.TestData.Generators;
using PracticeLab.Testing.Core.TestData.Models;

namespace PracticeLab.Testing.Core.TestData.Builders;

public sealed class LoanApplicationBuilder
{
    private readonly Faker _faker;
    private readonly Random _random;
    private PersonalDetails _personal;
    private EmploymentDetails _employment;
    private LoanRequest _loan;

    internal LoanApplicationBuilder(Faker faker, Random random, string uniqueSuffix)
    {
        _faker = faker;
        _random = random;

        var sex = _faker.PickRandom<Sex>();
        var firstName = _faker.Name.FirstName(sex == Sex.Male ? Bogus.DataSets.Name.Gender.Male : Bogus.DataSets.Name.Gender.Female);
        var lastName = _faker.Name.LastName();
        var birthDate = DateOnly.FromDateTime(_faker.Date.Past(yearsToGoBack: 40, refDate: DateTime.UtcNow.AddYears(-20)));

        _personal = new PersonalDetails(
            firstName,
            lastName,
            Pesel.Generate(_random, birthDate, sex),
            _faker.Random.Replace("???######").ToUpperInvariant(),
            TestEmail.For(firstName, lastName, uniqueSuffix),
            "+48" + _faker.Random.ReplaceNumbers("#########"));

        _employment = new EmploymentDetails(
            EmploymentType.Employed,
            _faker.Company.CompanyName(),
            _faker.Random.Int(4_000, 20_000),
            PolishIban.Generate(_random));

        _loan = new LoanRequest(5_000, 12, _faker.Commerce.ProductName(), LoanPurpose.Electronics);
    }

    public LoanApplicationBuilder WithPesel(string pesel)
    {
        _personal = _personal with { Pesel = pesel };
        return this;
    }

    public LoanApplicationBuilder WithEmail(string email)
    {
        _personal = _personal with { Email = email };
        return this;
    }

    public LoanApplicationBuilder SelfEmployed()
    {
        _employment = _employment with { Type = EmploymentType.SelfEmployed, Employer = string.Empty };
        return this;
    }

    public LoanApplicationBuilder Borrowing(int amount, int months)
    {
        _loan = _loan with { Amount = amount, Months = months };
        return this;
    }

    public LoanApplicationBuilder For(LoanPurpose purpose)
    {
        _loan = _loan with { Purpose = purpose };
        return this;
    }

    public LoanApplication Build() => new(_personal, _employment, _loan);
}
