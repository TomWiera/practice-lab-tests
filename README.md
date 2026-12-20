# PracticeLab tests

UI and API test automation for the [Practice Lab](https://www.wierachowski.pl) apps, written twice: once with Selenium WebDriver and once with Playwright for .NET, each in the style of its own tool.

[![ci](https://github.com/TomWiera/practice-lab-tests/actions/workflows/ci.yml/badge.svg)](https://github.com/TomWiera/practice-lab-tests/actions/workflows/ci.yml) · [Allure report](https://tomwiera.github.io/practice-lab-tests/)

## What it shows

| Pattern | Where |
|---|---|
| One DI container per run, config per system, CI detection, run summary | `src/PracticeLab.Testing.Core/Running/TestRunSetupBase.cs`, `Configuration/` |
| Options pattern with validation on start | `Core/Configuration/*Options.cs`, `ServiceCollectionExtensions.cs` |
| Per-test DI scope, logger, data seed and cleanup | `Core/Running/TestScope.cs`, `CleanupRegistry.cs`, `TestBase.cs` |
| Driver factory (local or Selenium Grid), option factory, waits, bounded infrastructure retry | `src/PracticeLab.Testing.Selenium/Driver/` |
| Page objects with composed actions, fluent navigation, page factory | `Selenium/Pages/`, `tests/PracticeLab.Selenium.Tests/Pages/` |
| Test steps with a screenshot on failure | `Selenium/SeleniumTestBase.cs`, `Reporting/FailureArtifacts.cs` |
| Playwright: role and label locators, web-first assertions | `tests/PracticeLab.Playwright.Tests/` |
| Playwright: trace and screenshot kept only on failure, shared storage state | `src/PracticeLab.Testing.Playwright/PlaywrightTestBase.cs`, `Browser/StorageState.cs` |
| Typed and raw HTTP clients, bearer token handler, explicit retry policy | `src/PracticeLab.Testing.Api/` |
| Bounded polling instead of sleeps | `Core/Polling/Poll.cs`, `Selenium/Driver/Downloads.cs` |
| Checksum generators (PESEL, NIP, REGON, IBAN), builders, seeded Bogus | `Core/TestData/` |
| Scenario ids and categories as constants | `Core/Scenarios/` |
| Expert app (Ticket Rush): shadow DOM, payment iframe, second tab, fake browser clock, URL test hooks, price oracle | `Core/Application/Ticket*.cs`, `tests/*/Pages/Ticket*.cs`, `tests/*/Tests/TicketRush*.cs` |
| Accessibility checks with axe | `Selenium/Reporting/AccessibilityScanner.cs`, `*/Tests/AccessibilityTests.cs` |
| Layering rules | `tests/PracticeLab.Architecture.Tests/LayeringTests.cs` |
| CI: suite per job, browser matrix, Allure report on GitHub Pages with a summary table, nightly run | `.github/workflows/ci.yml` |

Stack: .NET 10, NUnit 4, Selenium 4, Playwright for .NET, Microsoft.Extensions (DI, Options, Logging, Http.Resilience), Bogus, Allure, axe-core, NetArchTest.

## Running

```bash
dotnet build PracticeLab.slnx
pwsh tests/PracticeLab.Playwright.Tests/bin/Debug/net10.0/playwright.ps1 install
dotnet test --filter "TestCategory=Smoke"
BROWSER=firefox PRACTICELAB_Browser__Name=Firefox dotnet test --filter "TestCategory=Regression"
```

`BROWSER` picks the Playwright browser (`chromium`, `firefox`, `webkit`); `PRACTICELAB_Browser__Name` picks the Selenium one (`Chrome`, `Edge`, `Firefox`), and `PRACTICELAB_Browser__GridUrl` sends Selenium to a Selenium Grid instead of a local browser. In CI each Selenium browser runs on a Grid service container with managed downloads. Any setting can be overridden with a `PRACTICELAB_` environment variable or a local `appsettings.Development.json`. `PRACTICELAB_SEED` replays the test data of a failed run; the seed is logged when a test fails.

The bearer token test needs `PRACTICELAB_Credentials__ApiToken` (any value; in CI it comes from the `PRACTICELAB_API_TOKEN` secret) and is reported as inconclusive without it.

## Layout

```
src/PracticeLab.Testing.Core         configuration, run lifecycle, polling, test data, scenario catalog
src/PracticeLab.Testing.Selenium     driver, waits, page actions, navigation, axe scanner
src/PracticeLab.Testing.Playwright   base test, page base, storage state
src/PracticeLab.Testing.Api          typed and raw clients, auth, resilience
tests/PracticeLab.*.Tests            Selenium, Playwright, API and architecture tests
docs/practice-lab-map.md             exercises, locators and what each test checks
```

Rules for writing tests: [CONTRIBUTING.md](CONTRIBUTING.md).
