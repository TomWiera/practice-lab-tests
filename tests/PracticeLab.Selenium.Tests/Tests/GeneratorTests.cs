using Allure.NUnit.Attributes;
using PracticeLab.Selenium.Tests.Pages;
using PracticeLab.Testing.Core.Application;
using PracticeLab.Testing.Selenium;

namespace PracticeLab.Selenium.Tests.Tests;

[AllureFeature("Test data generators")]
public sealed class GeneratorTests : SeleniumTestBase
{
    [TestCase(ChecksumNumber.Pesel)]
    [TestCase(ChecksumNumber.Nip)]
    [TestCase(ChecksumNumber.Regon)]
    [Category(TestCategories.Regression)]
    [Scenario(ScenarioIds.ChecksumValidators)]
    public void Site_validator_agrees_with_our_checksum_generator(ChecksumNumber kind)
    {
        var valid = TestData.Generate(kind);
        var corrupted = ChecksumNumbers.WithCorruptedCheckDigit(valid);

        var validators = Step("Open the validators", () => Navigation.Open<GeneratorsPage>().OpenValidators());
        var validVerdict = Step($"Validate generated {kind} {valid}", () => validators.Validate(kind, valid));
        var corruptedVerdict = Step($"Validate corrupted {kind} {corrupted}", () => validators.Validate(kind, corrupted));

        Assert.Multiple(() =>
        {
            Assert.That(validVerdict, Is.EqualTo(ChecksumNumbers.ValidMessage(kind)), "generated number");
            Assert.That(corruptedVerdict, Does.StartWith(UiText.Validators.ChecksumMismatchPrefix), "corrupted check digit");
        });
    }
}
