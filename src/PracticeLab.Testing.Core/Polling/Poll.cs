using System.Diagnostics;

namespace PracticeLab.Testing.Core.Polling;

public static class Poll
{
    public static readonly TimeSpan DefaultInterval = TimeSpan.FromMilliseconds(250);

    public static async Task<T> UntilAsync<T>(
        Func<CancellationToken, Task<T>> probe,
        Func<T, bool> isSatisfied,
        TimeSpan timeout,
        string description,
        TimeSpan? interval = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(probe);
        ArgumentNullException.ThrowIfNull(isSatisfied);

        using var timer = new PeriodicTimer(interval ?? DefaultInterval);
        var stopwatch = Stopwatch.StartNew();
        T last;

        do
        {
            last = await probe(cancellationToken);
            if (isSatisfied(last))
            {
                return last;
            }
        }
        while (stopwatch.Elapsed < timeout && await timer.WaitForNextTickAsync(cancellationToken));

        throw new TimeoutException($"Timed out after {timeout.TotalSeconds:0.#}s waiting for {description}. Last value: {last}");
    }

    public static Task<T> UntilAsync<T>(
        Func<T> probe,
        Func<T, bool> isSatisfied,
        TimeSpan timeout,
        string description,
        TimeSpan? interval = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(probe);
        return UntilAsync(_ => Task.FromResult(probe()), isSatisfied, timeout, description, interval, cancellationToken);
    }
}
