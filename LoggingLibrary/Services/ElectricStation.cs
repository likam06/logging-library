public class ElectricStation : Refuelable
{
    private readonly Stats stats;
    private readonly Logger logger;

    public ElectricStation(Stats stats, Logger logger)
    {
        this.stats = stats;
        this.logger = logger;
    }

    public bool Accepts(CarType type)
    {
        return type == CarType.ELECTRIC;
    }

    public void Refuel(Car car)
    {
        stats.RecordFuel(car);

        logger.Log(LogLevel.INFO,
            "Refueling electric car " + car.Id);
    }
}