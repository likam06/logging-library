using System;
using System.Collections.Generic;

public class LoggerFactory
{
    private readonly Config config;
    private readonly LogLevel level;
    private readonly Formatter formatter;
    private readonly Sink sink;

    private readonly List<string> warnings = new();

    public LoggerFactory(Config config)
    {
        this.config = config;

        //reads the logging level
        string levelValue = ReadSetting("log.level", "INFO");

        level = levelValue.ToUpper() switch
        {
            "TRACE" => LogLevel.TRACE,
            "INFO" => LogLevel.INFO,
            "WARN" => LogLevel.WARN,
            "ERROR" => LogLevel.ERROR,
            _ => throw new ConfigException("Unknown log level: " + levelValue)
        };

        //creates the formatter
        string formatType = ReadSetting("log.format", "pattern");

        switch (formatType.ToLower())
        {
            case "pattern":
                formatter = new PatternFormatter(
                    ReadSetting("log.pattern", "[%t] [%l] [%n]: %m"));
                break;

            case "json":
            case "structured":
                formatter = new JsonFormatter();
                break;

            default:
                throw new ConfigException("Unknown formatter: " + formatType);
        }

        //creates the sinks
        List<Sink> sinks = new List<Sink>();

        string[] sinkNames = ReadSetting("log.sinks", "console").Split(',');

        foreach (string sinkName in sinkNames)
        {
            switch (sinkName.Trim().ToLower())
            {
                case "console":
                    sinks.Add(new ConsoleSink());
                    break;

                case "file":
                    sinks.Add(new FileSink(
                        ReadSetting("log.file", "app.log")));
                    break;

                default:
                    throw new ConfigException("Unknown sink: " + sinkName);
            }
        }

        sink = sinks.Count == 1 ? sinks[0] : new MultiSink(sinks);

        //logs missing configuration keys
        Logger warningLogger = new Logger(
            "LoggerFactory", formatter, sink, LogLevel.WARN);

        foreach (string warning in warnings)
        {
            warningLogger.Log(LogLevel.WARN, warning);
        }
    }

    //reads a setting or uses a default value
    private string ReadSetting(string key, string defaultValue)
    {
        string? value = config.Get(key);

        if (value == null)
        {
            warnings.Add("Missing " + key + ", using default: " + defaultValue);
            return defaultValue;
        }

        return value;
    }

    //creates a configured logger
    public Logger Create(string name)
    {
        return new Logger(name, formatter, sink, level);
    }
}