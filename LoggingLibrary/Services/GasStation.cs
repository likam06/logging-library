public class GasStation : Refuelable
{
    private readonly Stats stats;
    private readonly Logger logger;

    public GasStation(Stats stats, Logger logger)
    {
        this.stats = stats;
        this.logger = logger;
    }

    public bool Accepts(CarType type)
    {
        return type == CarType.GAS;
    }

    public void Refuel(Car car)
    {
        stats.RecordFuel(car);

        logger.Log(LogLevel.INFO,
            "Refueling gas car " + car.Id);
    }
}