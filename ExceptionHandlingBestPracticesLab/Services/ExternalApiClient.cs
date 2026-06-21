using ExceptionHandlingBestPracticesLab.Exceptions;

namespace ExceptionHandlingBestPracticesLab.Services;

public static class ExternalApiClient
{
    public static void CallExternalApi(int statusCode)
    {
        if (statusCode is >= 200 and <= 299)
        {
            Console.WriteLine("API call succeeded.");
            return;
        }

        throw new ApiException(statusCode, $"API returned HTTP {statusCode}.");
    }
}
