using Microsoft.Extensions.Logging;

namespace PracticeLab.Testing.Core.Running;

public sealed class CleanupRegistry(ILogger<CleanupRegistry> logger)
{
    private readonly Stack<(string Description, Func<Task> Action)> _actions = new();

    public void Register(string description, Func<Task> action) => _actions.Push((description, action));

    public void Register(string description, Action action)
    {
        ArgumentNullException.ThrowIfNull(action);
        Register(description, () =>
        {
            action();
            return Task.CompletedTask;
        });
    }

    public async Task RunAsync()
    {
        while (_actions.TryPop(out var cleanup))
        {
            try
            {
                await cleanup.Action();
                logger.LogInformation("Cleaned up {Item}", cleanup.Description);
            }
#pragma warning disable CA1031 // One failed cleanup must not stop the remaining ones from running.
            catch (Exception exception)
#pragma warning restore CA1031
            {
                logger.LogWarning(exception, "Cleanup failed for {Item}", cleanup.Description);
            }
        }
    }
}
