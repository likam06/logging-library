public interface Formatter
{
    string Format(LogLevel messageLevel, string name, string message);
}