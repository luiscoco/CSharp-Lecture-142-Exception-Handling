using ExceptionHandlingBestPracticesLab.Diagnostics;
using ExceptionHandlingBestPracticesLab.Exceptions;
using ExceptionHandlingBestPracticesLab.Services;

namespace ExceptionHandlingBestPracticesLab.Demos;

public static class CatchSpecificExceptionsDemo
{
    public static void Run()
    {
        Console.WriteLine("Catch Specific Exceptions Demo");

        var testCases = new (string? Input, int Denominator)[]
        {
            ("100", 2),
            ("abc", 2),
            ("100", 0),
            (null, 2)
        };

        foreach (var (input, denominator) in testCases)
        {
            try
            {
                Console.WriteLine($"{input ?? "<null>"} / {denominator} = {ReadAndDivide(input, denominator)}");
            }
            catch (FormatException ex)
            {
                // Catch the exception type you expect so recovery is clear.
                Console.WriteLine($"Invalid number: {ex.Message}");
            }
            catch (DivideByZeroException ex)
            {
                // Each catch block should do something meaningful.
                Console.WriteLine($"Cannot divide by zero: {ex.Message}");
            }
            catch (ArgumentNullException ex)
            {
                Console.WriteLine($"Missing input: {ex.ParamName}");
            }
        }
    }

    public static int ReadAndDivide(string? input, int denominator)
    {
        ArgumentNullException.ThrowIfNull(input);

        var value = int.Parse(input);
        return value / denominator;
    }
}

public static class AvoidCatchAllBestPracticeDemo
{
    public static void Run()
    {
        Console.WriteLine("Avoid Catch-All Blocks Demo");

        Console.WriteLine("Bad example: catch (Exception) hides the real failure.");
        try
        {
            PaymentService.ProcessDemoPayment("declined");
        }
        catch (Exception)
        {
            Console.WriteLine("Something went wrong.");
        }

        Console.WriteLine("Better example: catch only expected failures.");
        foreach (var scenario in new[] { "declined", "timeout", "invalid-state" })
        {
            try
            {
                PaymentService.ProcessDemoPayment(scenario);
            }
            catch (PaymentDeclinedException ex)
            {
                Console.WriteLine($"Payment was declined: {ex.Message}");
            }
            catch (TimeoutException ex)
            {
                Console.WriteLine($"Payment can be retried later: {ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Payment request was invalid: {ex.Message}");
            }
        }

        // Let unexpected exceptions propagate when you cannot recover safely.
    }
}

public static class EmptyCatchBlockAntiPatternDemo
{
    public static void Run()
    {
        Console.WriteLine("Empty Catch Block Anti-Pattern Demo");

        try
        {
            DeleteTemporaryFile("missing-file.tmp");
        }
        catch
        {
            // Bad example: silent failure hides useful information.
        }

        try
        {
            DeleteTemporaryFile("missing-file.tmp");
        }
        catch (FileNotFoundException)
        {
            // Safe to ignore because the goal was to ensure the temporary file is absent.
            Console.WriteLine("Temporary file was already missing.");
        }

        try
        {
            DeleteTemporaryFile("locked-file.tmp");
        }
        catch (IOException ex)
        {
            // Logging helps diagnose real cleanup problems.
            DemoLogger.LogError(ex, "Could not delete temporary file.");
        }

        // Unexpected exceptions are not caught here; silent failure is dangerous.
    }

    private static void DeleteTemporaryFile(string path)
    {
        if (path == "missing-file.tmp")
        {
            throw new FileNotFoundException("Temporary file is missing.", path);
        }

        throw new IOException("The file is locked by another process.");
    }
}

public static class CorrectRethrowDemo
{
    public static void Run()
    {
        Console.WriteLine("Correct Rethrow Demo");

        try
        {
            BadRethrow();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Bad rethrow reached boundary: {ex.Message}");
        }

        try
        {
            GoodRethrow();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Good rethrow reached boundary: {ex.Message}");
        }
    }

    private static void BadRethrow()
    {
        try
        {
            ThrowOriginalFailure();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
#pragma warning disable CA2200
            throw ex; // Bad: throw ex can damage the original stack trace.
#pragma warning restore CA2200
        }
    }

    private static void GoodRethrow()
    {
        try
        {
            ThrowOriginalFailure();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw; // Good: throw; preserves the original stack trace.
        }
    }

    private static void ThrowOriginalFailure() => throw new InvalidOperationException("Original failure.");
}

public static class ExceptionWrappingBestPracticeDemo
{
    public static void Run()
    {
        Console.WriteLine("Exception Wrapping Best Practice Demo");

        try
        {
            ConfigurationService.LoadApplicationConfiguration("missing-settings.json");
        }
        catch (ConfigurationLoadException ex)
        {
            Console.WriteLine(ex.Message);
            Console.WriteLine($"Inner exception preserved: {ex.InnerException?.GetType().Name}");
        }

        // Wrap when crossing architectural boundaries and keep InnerException.
    }
}

public static class ExceptionFiltersBestPracticeDemo
{
    public static void Run()
    {
        Console.WriteLine("Exception Filters with when Demo");

        foreach (var statusCode in new[] { 200, 404, 429, 503 })
        {
            try
            {
                ExternalApiClient.CallExternalApi(statusCode);
            }
            catch (ApiException ex) when (ex.StatusCode == 404)
            {
                Console.WriteLine("Resource was not found.");
            }
            catch (ApiException ex) when (ex.StatusCode == 429)
            {
                Console.WriteLine("Rate limited. Retry later.");
            }
            catch (ApiException ex) when (ex.StatusCode >= 500)
            {
                Console.WriteLine("Server failure. Consider retry policy.");
            }
        }

        // Filters decide whether a catch block applies; avoid complex business logic inside filters.
    }
}
