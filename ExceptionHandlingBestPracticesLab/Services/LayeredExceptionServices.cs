using ExceptionHandlingBestPracticesLab.Diagnostics;
using ExceptionHandlingBestPracticesLab.Exceptions;

namespace ExceptionHandlingBestPracticesLab.Services;

public sealed class ReportRepository
{
    public string LoadReport()
    {
        throw new IOException("Database file is not reachable.");
    }
}

public sealed class ReportService
{
    private readonly ReportRepository repository = new();

    public string GetReport()
    {
        try
        {
            return repository.LoadReport();
        }
        catch (IOException ex)
        {
            throw new DataAccessException("The report data could not be loaded.", ex);
        }
    }
}

public sealed class ReportApplication
{
    private readonly ReportService service = new();

    public void ShowReport()
    {
        try
        {
            Console.WriteLine(service.GetReport());
        }
        catch (DataAccessException ex)
        {
            DemoLogger.LogError(ex, "Report loading failed.");
            Console.WriteLine("Sorry, the report is unavailable right now.");
        }
    }
}
