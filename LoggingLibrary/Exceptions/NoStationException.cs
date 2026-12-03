using System;

public class NoStationException : Exception
{
    public NoStationException(string message) : base(message)
    {
    }
}