using System;

public class PatternFormatter : Formatter
{
    //stores the default format for log messages
    private static string format = "[%t] [%l] [%n]: %m";

    //generates random messages
    private static Random random = new Random();

    //stores an individual log pattern
    private readonly string? configuredPattern;

    public PatternFormatter(string? configuredPattern = null)
    {
        this.configuredPattern = configuredPattern;
    }

    //changes the default output format
    public static void SetFormat(string newFormat)
    {
        format = newFormat;
    }

    //formats a log message
    public string Format(LogLevel messageLevel, string name, string message)
    {
        string output = configuredPattern ?? format;

        //selects random messages based on the log level
        string[] randomMessages = messageLevel switch
        {
            LogLevel.TRACE => new[] { "Detailed execution step", "Checking internal process", "Debug information" },
            LogLevel.INFO => new[] { "Operation completed", "Process running", "Information update" },
            LogLevel.WARN => new[] { "Attention required", "Potential issue detected", "Check this situation" },
            LogLevel.ERROR => new[] { "Critical problem occurred", "Operation failed", "An error was detected" },
            _ => new[] { "Log message" }
        };

        output = output.Replace("%t", DateTime.Now.ToString("HH:mm:ss"));
        output = output.Replace("%n", name);
        output = output.Replace("%l", messageLevel.ToString());
        output = output.Replace("%r", randomMessages[random.Next(randomMessages.Length)]);
        output = output.Replace("%m", message);

        return output;
    }
}