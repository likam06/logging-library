using System.Collections.Generic;

public interface CarReader
{
    List<Car> ReadAll(string path);

    int RejectedCount { get; }
}