using OpenQA.Selenium;

namespace PracticeLab.Testing.Selenium.Driver;

public static class InfrastructureRetry
{
    public static T Execute<T>(Func<T> operation, int maxAttempts, Action<int> onRetry)
    {
        ArgumentNullException.ThrowIfNull(operation);
        ArgumentNullException.ThrowIfNull(onRetry);
        ArgumentOutOfRangeException.ThrowIfLessThan(maxAttempts, 1);

        for (var attempt = 1; ; attempt++)
        {
            try
            {
                return operation();
            }
            catch (WebDriverException) when (attempt < maxAttempts)
            {
                onRetry(attempt);
            }
        }
    }
}
