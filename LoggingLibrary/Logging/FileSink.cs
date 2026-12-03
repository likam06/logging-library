using System;
using System.IO;

public class FileSink : Sink
{
    //stores the path to the log file
    private readonly string path;

    //initializes the file path
    public FileSink(string path)
    {
        this.path = path;
    }

    //writes a log message to the file
    public void Write(string line)
    {
        File.AppendAllText(path, line + Environment.NewLine);
    }
}