using System;
using System.Text.Json;

public class JsonFormatter : Formatter
{
    //formats a log message as JSON
    public string Format(LogLevel messageLevel, string name, string message)
    {
        return JsonSerializer.Serialize(new
        {
            time = DateTime.Now.ToString("HH:mm:ss"),
            level = messageLevel.ToString(),
            logger = name,
            message = message
        });
    }
}