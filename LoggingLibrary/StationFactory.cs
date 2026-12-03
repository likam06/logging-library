using System;
using System.Collections.Generic;

public class StationFactory
{
    private readonly Stats stats;
    private readonly LoggerFactory loggerFactory;
    private readonly Logger logger;

    public StationFactory(Stats stats, LoggerFactory loggerFactory)
    {
        this.stats = stats;
        this.loggerFactory = loggerFactory;
        logger = loggerFactory.Create("StationFactory");
    }

    //creates all stations from the configuration
    public List<CarStation> CreateAll(Config config)
    {
        List<CarStation> stations = new List<CarStation>();

        foreach (var entry in config.GetStations())
        {
            try
            {
                string name = entry.Key.Substring(8);
                stations.Add(Create(name, entry.Value));
            }
            catch (ConfigException ex)
            {
                logger.Log(LogLevel.ERROR,
                    entry.Key + ": " + ex.Message);
            }
        }

        return stations;
    }

    //creates one station
    public CarStation Create(string name, string settings)
    {
        string[] parts = settings.Split(
            (char[]?)null,
            StringSplitOptions.RemoveEmptyEntries);

        if (name == "" || parts.Length < 3 || parts.Length > 4)
        {
            throw new ConfigException("Invalid station configuration");
        }

        Logger stationLogger = loggerFactory.Create(name);

        //creates the fueling service
        Refuelable fuel = parts[0] switch
        {
            "ELECTRIC" => new ElectricStation(stats, stationLogger),
            "GAS" => new GasStation(stats, stationLogger),
            _ => throw new ConfigException(
                "Unknown fuel type: " + parts[0])
        };

        //creates the restaurant service
        Dineable dining = parts[1] switch
        {
            "PEOPLE" => new PeopleDinner(stats, stationLogger),
            "ROBOTS" => new RobotDinner(stats, stationLogger),
            "NONE" => new NoDining(),
            _ => throw new ConfigException(
                "Unknown restaurant type: " + parts[1])
        };

        int capacity = 0;

        if (parts.Length == 4)
        {
            if (!int.TryParse(parts[3], out capacity) || capacity < 0)
            {
                throw new ConfigException("Invalid queue capacity");
            }
        }

        //creates the queue
        Queue<Car> queue;

        switch (parts[2])
        {
            case "circular":
                if (capacity <= 0)
                {
                    throw new ConfigException(
                        "Circular queue requires a positive capacity");
                }

                queue = new CircularQueue<Car>(capacity);
                break;

            case "linked":
                queue = new LinkedQueue<Car>();
                break;

            case "array":
                queue = new ArrayQueue<Car>();
                break;

            default:
                throw new ConfigException(
                    "Unknown queue type: " + parts[2]);
        }

        CarStation station = new CarStation(
            name, queue, fuel, dining, stationLogger);

        logger.Log(LogLevel.INFO,
            "Station " + name + " created: " + settings);

        return station;
    }
}