using System;

public class ConfigException : Exception
{
    public ConfigException(string message) : base(message)
    {
    }
}