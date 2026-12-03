using System;

public class ConsoleSink : Sink
{
    //writes a log message to the console
    public void Write(string line)
    {
        Console.WriteLine(line);
    }
}