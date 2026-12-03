using System;

public class Logger
{
    private readonly string name;
    private readonly Formatter formatter;
    private readonly Sink sink;

    //default logging level
    private static LogLevel level = LogLevel.TRACE;

    //individual logging level
    private readonly LogLevel? configuredLevel;

    public Logger(string name, Formatter formatter, Sink sink,
                  LogLevel? configuredLevel = null)
    {
        this.name = name;
        this.formatter = formatter;
        this.sink = sink;
        this.configuredLevel = configuredLevel;
    }

    public static void SetLevel(LogLevel newLevel)
    {
        level = newLevel;
    }

    public void Log(LogLevel messageLevel, string message)
    {
        if (messageLevel < (configuredLevel ?? level))
        {
            return;
        }

        string output = formatter.Format(messageLevel, name, message);

        sink.Write(output);
    }
}