namespace ExceptionHandlingBestPracticesLab.Exceptions;

public sealed class ConfigurationLoadException : Exception
{
    public ConfigurationLoadException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
