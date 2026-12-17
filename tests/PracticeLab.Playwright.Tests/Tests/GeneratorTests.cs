using Allure.NUnit.Attributes;
using PracticeLab.Playwright.Tests.Pages;
using PracticeLab.Testing.Core.Application;
using PracticeLab.Testing.Playwright;

namespace PracticeLab.Playwright.Tests.Tests;

[AllureFeature("Test data generators")]
public sealed class GeneratorTests : PlaywrightTestBase
{
    [TestCase(ChecksumNumber.Pesel)]
    [TestCase(ChecksumNumber.Nip)]
    [TestCase(ChecksumNumber.Regon)]
    [Category(TestCategories.Regression)]
    [Scenario(ScenarioIds.ChecksumValidators)]
    public async Task Site_validator_agrees_with_our_checksum_generator(ChecksumNumber kind)
    {
        var valid = TestData.Generate(kind);
        var corrupted = ChecksumNumbers.WithCorruptedCheckDigit(valid);

        var generators = await (await Navigation.OpenAsync<GeneratorsPage>()).OpenValidatorsAsync();

        var verdict = await StepAsync($"Validate generated {kind} {valid}", () => generators.ValidateAsync(kind, valid));
        await Expect(verdict).ToHaveTextAsync(ChecksumNumbers.ValidMessage(kind));

        await StepAsync($"Validate corrupted {kind} {corrupted}", () => generators.ValidateAsync(kind, corrupted));
        await Expect(verdict).ToContainTextAsync(UiText.Validators.ChecksumMismatchPrefix);
    }
}
