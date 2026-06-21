namespace ExceptionHandlingBestPracticesLab.Services;

public static class AsyncDemoService
{
    public static async Task<string> FetchDataAsync(string url)
    {
        await Task.Delay(25);

        return url switch
        {
            "https://demo/success" => "Demo data",
            "https://demo/timeout" => throw new TimeoutException("The request timed out."),
            _ => throw new InvalidOperationException("The URL is not configured for this demo.")
        };
    }

    public static async Task ProcessLongRunningWorkAsync(CancellationToken cancellationToken)
    {
        for (var step = 0; step < 3; step++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            await Task.Delay(25, cancellationToken);
        }
    }

    public static async Task<string> RunAndReportCancellationAsync(CancellationToken cancellationToken)
    {
        try
        {
            await ProcessLongRunningWorkAsync(cancellationToken);
            return "Completed";
        }
        catch (OperationCanceledException)
        {
            return "Canceled";
        }
    }

    public static async Task<IReadOnlyList<Exception>> GetWhenAllFailuresAsync()
    {
        var tasks = new[]
        {
            Task.Run(async () =>
            {
                await Task.Delay(10);
                return "ok";
            }),
            Task.Run<string>(async () =>
            {
                await Task.Delay(10);
                throw new TimeoutException("Service A timed out.");
            }),
            Task.Run<string>(async () =>
            {
                await Task.Delay(10);
                throw new InvalidOperationException("Service B returned invalid data.");
            })
        };

        try
        {
            await Task.WhenAll(tasks);
        }
        catch
        {
            // Awaiting WhenAll surfaces failure; inspect individual tasks for per-task details.
        }

        return tasks
            .Where(task => task.IsFaulted)
            .SelectMany(task => task.Exception?.InnerExceptions ?? [])
            .ToList();
    }
}
