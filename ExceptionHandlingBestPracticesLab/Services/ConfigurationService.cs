using ExceptionHandlingBestPracticesLab.Exceptions;

namespace ExceptionHandlingBestPracticesLab.Services;

public static class ConfigurationService
{
    public static string ReadConfigurationFile(string path)
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException("Required configuration file was not found.", path);
        }

        return File.ReadAllText(path);
    }

    public static string LoadApplicationConfiguration(string path)
    {
        try
        {
            return ReadConfigurationFile(path);
        }
        catch (FileNotFoundException ex)
        {
            // Wrapping adds higher-level context while preserving the original cause.
            throw new ConfigurationLoadException("Application configuration could not be loaded.", ex);
        }
    }
}
