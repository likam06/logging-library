public class RobotDinner : Dineable
{
    private readonly Stats stats;
    private readonly Logger logger;

    public RobotDinner(Stats stats, Logger logger)
    {
        this.stats = stats;
        this.logger = logger;
    }

    public bool Accepts(Passengers passengers)
    {
        return passengers == Passengers.ROBOTS;
    }

    public void ServeDinner(Car car)
    {
        stats.RecordDinner(car);

        logger.Log(LogLevel.INFO,
            "Serving dinner to robots in car " + car.Id);
    }
}