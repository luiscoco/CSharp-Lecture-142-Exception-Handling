using ExceptionHandlingBestPracticesLab.Diagnostics;
using ExceptionHandlingBestPracticesLab.Exceptions;
using ExceptionHandlingBestPracticesLab.Models;
using ExceptionHandlingBestPracticesLab.Services;

namespace ExceptionHandlingBestPracticesLab.Demos;

public static class GuardClausesDemo
{
    public static void Run()
    {
        Console.WriteLine("Guard Clauses and Meaningful Exceptions Demo");
        var service = new UserRegistrationService();

        foreach (var user in new[] { ("student@example.com", 21), ("missing-at", 21), ("teen@example.com", 16) })
        {
            try
            {
                var registered = service.Register(user.Item1, user.Item2);
                Console.WriteLine($"Registered {registered.Email}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Caller passed invalid data: {ex.Message}");
            }
        }

        // Guard clauses keep the main method logic clean and fail fast on contract violations.
    }
}

public static class AvoidExceptionsForValidationDemo
{
    public static void Run()
    {
        Console.WriteLine("Avoid Exceptions for Expected Validation Demo");

        foreach (var input in new[] { "123", "abc", "", "-5" })
        {
            try
            {
                Console.WriteLine($"Exception-based parser: {ProductIdParser.ParseProductIdWithException(input)}");
            }
            catch (Exception ex) when (ex is FormatException or ArgumentOutOfRangeException)
            {
                Console.WriteLine($"Bad for common validation path: {input} -> {ex.GetType().Name}");
            }

            if (ProductIdParser.TryParseProductId(input, out var productId))
            {
                Console.WriteLine($"Try pattern accepted product id {productId}.");
            }
            else
            {
                Console.WriteLine($"Try pattern rejected expected invalid input '{input}'.");
            }
        }

        // TryParse-style APIs are clearer for common validation paths.
    }
}

public static class ResultPatternDemo
{
    public static void Run()
    {
        Console.WriteLine("Result Pattern for Business Validation Demo");

        foreach (var request in new[] { ("student@example.com", 20), ("", 20), ("student.example.com", 20), ("teen@example.com", 16) })
        {
            var result = ResultRegistrationService.RegisterUser(request.Item1, request.Item2);
            Console.WriteLine(result.Success
                ? $"Registered {result.Value!.Email}"
                : $"Validation failed: {result.Error}");
        }

        // Result makes expected business validation explicit in the return type.
    }
}

public static class ExceptionsVsResultDecisionDemo
{
    public static void Run()
    {
        Console.WriteLine("Exceptions vs Result Pattern Decision Demo");

        var validation = ResultRegistrationService.RegisterUser("", 17);
        Console.WriteLine($"Business validation uses Result: {validation.Error}");

        try
        {
            ConfigurationService.LoadApplicationConfiguration("required-settings.json");
        }
        catch (ConfigurationLoadException ex)
        {
            Console.WriteLine($"Infrastructure failure uses exception: {ex.Message}");
        }

        // Choose based on whether the failure is expected, recoverable, and part of normal flow.
    }
}

public static class LoggingWithoutSwallowingDemo
{
    public static void Run()
    {
        Console.WriteLine("Logging Without Swallowing Demo");

        try
        {
            try
            {
                RunOperation();
            }
            catch (InvalidOperationException ex)
            {
                DemoLogger.LogError(ex, "Operation failed.");
                throw; // Logging alone does not mean the exception was handled.
            }
        }
        catch (InvalidOperationException)
        {
            Console.WriteLine("The caller still knows the operation failed.");
        }
    }

    private static void RunOperation() => throw new InvalidOperationException("The operation is not valid now.");
}

public static class FinallyAntiPatternDemo
{
    public static void Run()
    {
        Console.WriteLine("Do Not Throw from finally Demo");

        try
        {
            BadFinally();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Bad finally hid the original exception with: {ex.Message}");
        }

        try
        {
            BetterFinally();
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Original exception preserved: {ex.Message}");
        }
    }

    private static void BadFinally()
    {
        try
        {
            throw new InvalidOperationException("Original operation failed.");
        }
        finally
        {
            throw new IOException("Cleanup failed and hid the original exception.");
        }
    }

    private static void BetterFinally()
    {
        try
        {
            throw new InvalidOperationException("Original operation failed.");
        }
        finally
        {
            try
            {
                SafeCleanup();
            }
            catch (IOException ex)
            {
                DemoLogger.LogError(ex, "Cleanup failed.");
            }
        }
    }

    private static void SafeCleanup() => throw new IOException("Cleanup failure was logged without masking the original.");
}

public static class UsingInsteadOfFinallyDemo
{
    public static void Run()
    {
        Console.WriteLine("using Instead of Manual finally Demo");

        FakeFileSession? manualSession = null;
        try
        {
            manualSession = new FakeFileSession("manual.txt");
            manualSession.Write("Manual try-finally cleanup.");
        }
        finally
        {
            manualSession?.Dispose();
        }

        using var usingSession = new FakeFileSession("using.txt");
        usingSession.Write("using communicates ownership and lifetime clearly.");
    }
}

public sealed class FakeFileSession : IDisposable
{
    private readonly string fileName;
    private bool disposed;

    public FakeFileSession(string fileName)
    {
        this.fileName = fileName;
        Console.WriteLine($"Opened {fileName}");
    }

    public void Write(string text)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        Console.WriteLine($"{fileName}: {text}");
    }

    public void Dispose()
    {
        if (!disposed)
        {
            disposed = true;
            Console.WriteLine($"Closed {fileName}");
        }
    }
}

public static class RestoreStateOnFailureDemo
{
    public static void Run()
    {
        Console.WriteLine("Restore State on Failure Demo");

        var source = new BankAccount(100);
        var target = new BankAccount(25);

        try
        {
            source.TransferToBad(target, 10);
        }
        catch (InvalidOperationException)
        {
            Console.WriteLine($"Bad transfer left balances as source={source.Balance}, target={target.Balance}");
        }

        source = new BankAccount(100);
        target = new BankAccount(25);

        try
        {
            source.TransferToSafely(target, 10, simulateFailure: true);
        }
        catch (InvalidOperationException)
        {
            Console.WriteLine($"Safe transfer restored balances as source={source.Balance}, target={target.Balance}");
        }

        // Validate before mutating; if partial mutation can fail, design rollback or compensation.
    }
}

public static class CustomExceptionsThatAddValueDemo
{
    public static void Run()
    {
        Console.WriteLine("Custom Exceptions That Add Value Demo");

        try
        {
            PaymentService.ProcessPayment("DemoPay", "txn-1001");
        }
        catch (PaymentProcessingException ex)
        {
            Console.WriteLine($"{ex.Provider} failed for {ex.TransactionId}: {ex.Message}");
            Console.WriteLine($"Inner exception preserved: {ex.InnerException?.GetType().Name}");
        }

        // Custom exceptions should add useful context, not exist for every small error.
    }
}
