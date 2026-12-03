using System;
using System.IO;
using System.Collections.Generic;

public class LinesCarReader : CarReader
{
    private readonly Logger logger;

    public int RejectedCount { get; private set; }

    public LinesCarReader(Logger logger)
    {
        this.logger = logger;
    }

    //reads all valid cars from the text file
    public List<Car> ReadAll(string path)
    {
        List<Car> cars = new List<Car>();
        RejectedCount = 0;

        foreach (string line in File.ReadLines(path))
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            try
            {
                Car car = Parse(line);
                cars.Add(car);

                logger.Log(LogLevel.TRACE, "Car " + car.Id + " was read");
            }
            catch (InvalidCarException ex)
            {
                RejectedCount++;
                logger.Log(LogLevel.ERROR, ex.Message);
            }
        }

        return cars;
    }

    //validates and converts one line into a Car object
    private Car Parse(string line)
    {
        string[] parts = line.Split(
            (char[]?)null, StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length != 5)
        {
            throw new InvalidCarException(
                "Expected 5 fields: " + line);
        }

        if (!int.TryParse(parts[0], out int id))
        {
            throw new InvalidCarException(
                "Invalid car ID: " + parts[0]);
        }

        if (parts[1] != "ELECTRIC" && parts[1] != "GAS")
        {
            throw new InvalidCarException(
                "Car " + id + ": unknown type " + parts[1]);
        }

        CarType type = Enum.Parse<CarType>(parts[1]);

        if (parts[2] != "PEOPLE" && parts[2] != "ROBOTS")
        {
            throw new InvalidCarException(
                "Car " + id + ": invalid passengers " + parts[2]);
        }

        Passengers passengers = Enum.Parse<Passengers>(parts[2]);

        if (!bool.TryParse(parts[3], out bool isDining))
        {
            throw new InvalidCarException(
                "Car " + id + ": invalid dining value");
        }

        if (!int.TryParse(parts[4], out int consumption)
            || consumption < 0)
        {
            throw new InvalidCarException(
                "Car " + id + ": invalid consumption " + parts[4]);
        }

        return new Car(id, type, passengers, isDining, consumption);
    }
}