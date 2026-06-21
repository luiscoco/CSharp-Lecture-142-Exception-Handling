using ExceptionHandlingBestPracticesLab.Models;

namespace ExceptionHandlingBestPracticesLab.Services;

public static class ResultRegistrationService
{
    public static Result<User> RegisterUser(string? email, int age)
    {
        // Business validation is expected, recoverable, and useful to return explicitly.
        if (string.IsNullOrWhiteSpace(email))
        {
            return Result<User>.Fail("Email is required.");
        }

        if (!email.Contains('@', StringComparison.Ordinal))
        {
            return Result<User>.Fail("Email must contain @.");
        }

        if (age < 18)
        {
            return Result<User>.Fail("Age must be at least 18.");
        }

        return Result<User>.Ok(new User(email, age));
    }
}
