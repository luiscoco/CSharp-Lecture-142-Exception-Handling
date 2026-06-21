using ExceptionHandlingBestPracticesLab.Diagnostics;
using ExceptionHandlingBestPracticesLab.Exceptions;
using ExceptionHandlingBestPracticesLab.Services;

namespace ExceptionHandlingBestPracticesLab.Demos;

public static class AsyncExceptionHandlingBestPracticesDemo
{
    public static async Task RunAsync()
    {
        Console.WriteLine("Async Exception Handling Best Practices Demo");

        foreach (var url in new[] { "https://demo/success", "https://demo/timeout", "https://demo/unknown" })
        {
            try
            {
                var data = await AsyncDemoService.FetchDataAsync(url);
                Console.WriteLine(data);
            }
            catch (TimeoutException ex)
            {
                Console.WriteLine($"Recoverable async timeout: {ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Unexpected async operation state: {ex.Message}");
            }
        }

        // Exceptions from async methods are observed when awaited.
    }
}

public static class TaskWhenAllExceptionHandlingDemo
{
    public static async Task RunAsync()
    {
        Console.WriteLine("Task.WhenAll Exception Handling Demo");
        var failures = await AsyncDemoService.GetWhenAllFailuresAsync();

        foreach (var failure in failures)
        {
            Console.WriteLine($"{failure.GetType().Name}: {failure.Message}");
        }

        // Task.WhenAll completes after all tasks complete; inspect tasks for per-task failures.
    }
}

public static class CancellationHandlingBestPracticeDemo
{
    public static async Task RunAsync()
    {
        Console.WriteLine("Cancellation Handling Best Practice Demo");

        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        try
        {
            await AsyncDemoService.ProcessLongRunningWorkAsync(cts.Token);
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Work was canceled by request. This is not logged as an error.");
        }
        catch (Exception ex)
        {
            DemoLogger.LogError(ex, "Long-running work failed.");
        }

        // Pass CancellationToken through async call chains and treat cancellation separately.
    }
}

public static class LayeredExceptionHandlingBestPracticeDemo
{
    public static void Run()
    {
        Console.WriteLine("Layered Exception Handling Best Practice Demo");
        new ReportApplication().ShowReport();

        // Repository throws IOException; service wraps it; application logs and shows a safe message.
    }
}

public static class GlobalBoundaryHandlingDemo
{
    public static void Run()
    {
        Console.WriteLine("Global Boundary Handling Demo");

        foreach (var command in new[] { "ok", "known-failure", "crash" })
        {
            var exitCode = RunApplicationCommand(command);
            Console.WriteLine($"{command} -> exit code {exitCode}");
        }

        // Application boundaries are one of the few places where catch-all handling can be appropriate.
    }

    public static int RunApplicationCommand(string command)
    {
        try
        {
            ExecuteCommand(command);
            return 0;
        }
        catch (ApplicationCommandException ex)
        {
            Console.WriteLine($"Command failed: {ex.Message}");
            return 2;
        }
        catch (Exception ex)
        {
            DemoLogger.LogError(ex, "Unexpected application failure.");
            Console.WriteLine("An unexpected error occurred.");
            return 1;
        }
    }

    private static void ExecuteCommand(string command)
    {
        switch (command)
        {
            case "ok":
                Console.WriteLine("Command completed.");
                break;
            case "known-failure":
                throw new ApplicationCommandException("The command arguments are invalid.");
            default:
                throw new InvalidOperationException("Unexpected command processor failure.");
        }
    }
}

public static class ExceptionHandlingAntiPatternsDemo
{
    public static void Run()
    {
        Console.WriteLine("Exception Handling Anti-Patterns Demo");

        Console.WriteLine("1. Empty catch -> document intentional ignores or log IOException.");
        Console.WriteLine("2. catch (Exception) everywhere -> catch specific exceptions or handle at boundaries.");
        Console.WriteLine("3. throw ex; -> use throw; to preserve stack traces.");
        Console.WriteLine("4. throw new Exception -> throw a specific exception type.");
        Console.WriteLine("5. Losing InnerException -> pass the original exception as InnerException.");
        Console.WriteLine("6. Logging and swallowing -> rethrow when callers still need to know.");
        Console.WriteLine("7. Exceptions for validation -> use Try or Result for expected failures.");
        Console.WriteLine("8. Throwing from finally -> log cleanup failures without hiding the original.");
        Console.WriteLine("9. Returning fake success -> return failure or rethrow.");
        Console.WriteLine("10. Treating cancellation as an error -> catch OperationCanceledException separately.");

        // The corrected versions are demonstrated by the focused demos throughout this lab.
    }
}

public sealed class ExceptionDocumentationDemo
{
    public void Run()
    {
        Console.WriteLine("XML Documentation for Exceptions Demo");

        try
        {
            RegisterUser("student.example.com", 17);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Documented caller-fixable exception: {ex.GetType().Name}");
        }

        // Public APIs should document important exceptions that callers can prevent or handle.
    }

    /// <summary>
    /// Registers a user when the supplied values satisfy the public API contract.
    /// </summary>
    /// <param name="email">The user's email address. It must contain an at sign.</param>
    /// <param name="age">The user's age. It must be at least 18.</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="email"/> is missing or invalid.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="age"/> is below 18.</exception>
    public void RegisterUser(string email, int age)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@', StringComparison.Ordinal))
        {
            throw new ArgumentException("Email is required and must contain @.", nameof(email));
        }

        if (age < 18)
        {
            throw new ArgumentOutOfRangeException(nameof(age), "Users must be at least 18 years old.");
        }

        Console.WriteLine($"Registered {email}");
    }
}
