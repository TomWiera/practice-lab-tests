# Contributing

## Test quality rules

1. Every expected result has an assertion on something the user can see: text, state, a value in a field, a downloaded file. "Element exists" is not a result.
2. Related checks go into one `Assert.Multiple` (or consecutive web-first `Expect` calls in Playwright), each with a message that names what is checked.
3. No `Assert.Pass`, and no catching exceptions that should fail the test.
4. `Assert.Inconclusive` only when a precondition is missing, never to hide a failure.
5. Values come from configuration, constants (`UiText`, `ShopCatalog`, `IssueBoard`) and factories (`TestDataFactory`). Literals are fine only for the value under test in a boundary case.
6. Secrets only from environment variables (`PRACTICELAB_...`) locally and GitHub secrets in CI. Nothing secret in `appsettings*.json`.
7. No `Thread.Sleep` or `Task.Delay` in tests. Wait for a condition: `WebDriverWait`, `Expect`, or `Poll.UntilAsync` with a timeout.
8. A flaky test is fixed with a better wait or locator, not with retries or a longer timeout.

## Conventions

- Every test has a run category (`TestCategories`) and a scenario id (`[Scenario(ScenarioIds...)]`). The same scenario id is used by the Selenium and the Playwright implementation.
- Tests create their own unique data. Data a test creates outside the browser is registered with `Cleanup` so it is removed even when an assertion fails. The Practice Lab apps keep state in the page only, so UI data disappears with the browser.
- `[NonParallelizable]` only for tests that touch shared state.
- Page objects take their dependencies through the constructor and create the next page through the page factory.
- Tests never call Selenium directly; the architecture tests enforce it.
