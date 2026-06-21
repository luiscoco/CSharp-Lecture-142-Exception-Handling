namespace ExceptionHandlingBestPracticesLab.Diagnostics;

public static class DemoLogger
{
    private static readonly List<string> Entries = [];

    public static IReadOnlyList<string> LogEntries => Entries;

    public static void LogError(Exception ex, string message)
    {
        // Logging adds diagnostic value, but do not include passwords, tokens, or private data.
        var entry = $"ERROR: {message} ({ex.GetType().Name}: {ex.Message})";
        Entries.Add(entry);
        Console.WriteLine(entry);
    }

    public static void Clear() => Entries.Clear();
}
