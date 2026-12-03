using System.Collections.Generic;
public class MultiSink : Sink
{
    //stores all sinks
    private readonly List<Sink> sinks;

    public MultiSink(List<Sink> sinks)
    {
        this.sinks = sinks;
    }

    //writes the message to every sink
    public void Write(string line)
    {
        foreach (Sink sink in sinks)
        {
            sink.Write(line);
        }
    }
}