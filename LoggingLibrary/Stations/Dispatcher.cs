using System;
using System.Collections.Generic;

public class Dispatcher
{
    private readonly List<CarStation> stations;
    private readonly int serveEvery;
    private readonly Logger logger;

    private int processed = 0;

    public Dispatcher(List<CarStation> stations,
                      int serveEvery, Logger logger)
    {
        if (serveEvery <= 0)
        {
            throw new ConfigException(
                "serve.every must be positive");
        }

        this.stations = stations;
        this.serveEvery = serveEvery;
        this.logger = logger;
    }

    //finds a suitable station for the car
    public void Dispatch(Car car)
    {
        try
        {
            foreach (CarStation station in stations)
            {
                if (!station.CanServe(car))
                {
                    continue;
                }

                if (station.IsFull())
                {
                    logger.Log(LogLevel.WARN,
                        "Station " + station.Name +
                        " is full, trying the next one");

                    continue;
                }

                station.AddCar(car);
                return;
            }

            throw new NoStationException(
                "No station for car " + car.Id);
        }
        finally
        {
            processed++;

            if (processed % serveEvery == 0)
            {
                ServeAll();
            }
        }
    }

    //serves cars at every station
    private void ServeAll()
    {
        foreach (CarStation station in stations)
        {
            station.ServeCars();
        }
    }

    //serves the remaining cars
    public void Finish()
    {
        ServeAll();
    }
}