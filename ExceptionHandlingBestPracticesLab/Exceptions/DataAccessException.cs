namespace ExceptionHandlingBestPracticesLab.Exceptions;

public sealed class DataAccessException : Exception
{
    public DataAccessException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
