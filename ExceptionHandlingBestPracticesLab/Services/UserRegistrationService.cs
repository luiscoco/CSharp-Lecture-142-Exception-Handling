using ExceptionHandlingBestPracticesLab.Models;

namespace ExceptionHandlingBestPracticesLab.Services;

public sealed class UserRegistrationService
{
    /// <summary>
    /// Registers a user after checking the method contract.
    /// </summary>
    /// <param name="email">The user's email address.</param>
    /// <param name="age">The user's age.</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="email"/> is missing or invalid.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="age"/> is below 18.</exception>
    public User Register(string email, int age)
    {
        // Guard clauses fail fast when the caller violates the method contract.
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@', StringComparison.Ordinal))
        {
            throw new ArgumentException("Email is required and must contain @.", nameof(email));
        }

        if (age < 18)
        {
            throw new ArgumentOutOfRangeException(nameof(age), "Users must be at least 18 years old.");
        }

        return new User(email, age);
    }
}
