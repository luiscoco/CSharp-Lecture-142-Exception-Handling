namespace ExceptionHandlingBestPracticesLab.Exercises;

public static class ExceptionBestPracticesStudentChallenges
{
    public static void Run()
    {
        Console.WriteLine("Exception Best Practices Student Challenges");

        var challenges = new[]
        {
            "Catch specific exceptions for parsing and division.",
            "Refactor a catch-all block.",
            "Refactor an empty catch block.",
            "Correct throw ex; into throw;.",
            "Wrap an exception with InnerException.",
            "Use exception filters with when.",
            "Replace exception-based validation with Try pattern.",
            "Replace business validation exceptions with Result pattern.",
            "Add guard clauses with meaningful exceptions.",
            "Use using instead of finally for IDisposable cleanup.",
            "Handle async exceptions with await.",
            "Handle Task.WhenAll failures.",
            "Handle cancellation separately.",
            "Create a custom exception that adds value.",
            "Create a layered exception handling example.",
            "Refactor exception anti-patterns."
        };

        for (var index = 0; index < challenges.Length; index++)
        {
            Console.WriteLine($"{index + 1}. {challenges[index]}");
        }
    }

    public static void ShowSolutions()
    {
        Console.WriteLine("Student Challenge Solutions");
        Console.WriteLine("1. Use FormatException, DivideByZeroException, and ArgumentNullException catch blocks.");
        Console.WriteLine("2. Replace catch (Exception) with known exceptions and let unknown failures propagate.");
        Console.WriteLine("3. Ignore FileNotFoundException only when absence is acceptable; log IOException.");
        Console.WriteLine("4. Log, add value, and rethrow with throw;.");
        Console.WriteLine("5. throw new HigherLevelException(message, ex);");
        Console.WriteLine("6. Use catch (ApiException ex) when (ex.StatusCode == 404).");
        Console.WriteLine("7. Return bool TryParseProductId(string input, out int productId).");
        Console.WriteLine("8. Return Result<User>.Fail(error) for expected business validation.");
        Console.WriteLine("9. Throw ArgumentException or ArgumentOutOfRangeException with nameof.");
        Console.WriteLine("10. Prefer using var session = new FakeFileSession(...); for IDisposable resources.");
        Console.WriteLine("11. Put try-catch around await when you can recover.");
        Console.WriteLine("12. Await Task.WhenAll, then inspect each task for failures.");
        Console.WriteLine("13. Catch OperationCanceledException separately and avoid error logging for expected cancellation.");
        Console.WriteLine("14. Add fields such as Provider and TransactionId and preserve InnerException.");
        Console.WriteLine("15. Repository throws low-level exception; service wraps; app logs and shows safe message.");
        Console.WriteLine("16. Replace silent catches, fake success, generic exceptions, and validation exceptions with explicit patterns.");
    }
}
