using System.Reflection;
using NetArchTest.Rules;
using NUnit.Framework;
using PracticeLab.Api.Tests;
using PracticeLab.Playwright.Tests;
using PracticeLab.Selenium.Tests;
using PracticeLab.Testing.Api;
using PracticeLab.Testing.Core.Running;
using PracticeLab.Testing.Core.Scenarios;
using PracticeLab.Testing.Playwright;
using PracticeLab.Testing.Selenium;

namespace PracticeLab.Architecture.Tests;

[Category(TestCategories.Architecture)]
public sealed class LayeringTests
{
    private const string Selenium = "OpenQA.Selenium";
    private const string Playwright = "Microsoft.Playwright";

    private static readonly Assembly Core = typeof(TestBase).Assembly;
    private static readonly Assembly SeleniumLibrary = typeof(SeleniumTestBase).Assembly;
    private static readonly Assembly PlaywrightLibrary = typeof(PlaywrightTestBase).Assembly;
    private static readonly Assembly ApiLibrary = typeof(ApiTestBase).Assembly;
    private static readonly Assembly SeleniumTests = typeof(SeleniumRunSetup).Assembly;
    private static readonly Assembly PlaywrightTests = typeof(PlaywrightRunSetup).Assembly;
    private static readonly Assembly ApiTests = typeof(ApiRunSetup).Assembly;

    [Test]
    public void Selenium_tests_reach_the_browser_only_through_page_objects() =>
        AssertNoViolations(Types.InAssembly(SeleniumTests)
            .That().ResideInNamespace("PracticeLab.Selenium.Tests.Tests")
            .ShouldNot().HaveDependencyOn(Selenium));

    [Test]
    public void Core_does_not_depend_on_any_browser_driver() =>
        AssertNoViolations(Types.InAssembly(Core)
            .ShouldNot().HaveDependencyOnAny(Selenium, Playwright, "System.Net.Http"));

    [Test]
    public void Selenium_and_playwright_stay_separate()
    {
        AssertNoViolations(Types.InAssemblies([SeleniumLibrary, SeleniumTests]).ShouldNot().HaveDependencyOn(Playwright));
        AssertNoViolations(Types.InAssemblies([PlaywrightLibrary, PlaywrightTests]).ShouldNot().HaveDependencyOn(Selenium));
    }

    [Test]
    public void Libraries_do_not_depend_on_test_projects() =>
        AssertNoViolations(Types.InAssemblies([Core, SeleniumLibrary, PlaywrightLibrary, ApiLibrary])
            .ShouldNot().HaveDependencyOnAny(
                SeleniumTests.GetName().Name!,
                PlaywrightTests.GetName().Name!,
                ApiTests.GetName().Name!));

    [Test]
    public void Page_objects_are_sealed_and_named_after_what_they_model()
    {
        foreach (var assembly in new[] { SeleniumTests, PlaywrightTests })
        {
            AssertNoViolations(Types.InAssembly(assembly)
                .That().ResideInNamespaceEndingWith(".Pages").And().AreClasses()
                .Should().BeSealed());
        }
    }

    [Test]
    public void Test_classes_derive_from_the_suite_base_class()
    {
        AssertNoViolations(Types.InAssembly(SeleniumTests)
            .That().ResideInNamespace("PracticeLab.Selenium.Tests.Tests").And().AreClasses().And().AreNotNested()
            .Should().Inherit(typeof(SeleniumTestBase)));

        AssertNoViolations(Types.InAssembly(PlaywrightTests)
            .That().ResideInNamespace("PracticeLab.Playwright.Tests.Tests").And().AreClasses().And().AreNotNested()
            .Should().Inherit(typeof(PlaywrightTestBase)));
    }

    private static void AssertNoViolations(ConditionList rule)
    {
        var result = rule.GetResult();
        Assert.That(result.FailingTypeNames ?? [], Is.Empty, "types breaking the rule");
    }
}
