namespace ExceptionHandlingBestPracticesLab.Exceptions;

public sealed class ApplicationCommandException : Exception
{
    public ApplicationCommandException(string message)
        : base(message)
    {
    }
}
