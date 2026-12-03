public class PeopleDinner : Dineable
{
    private readonly Stats stats;
    private readonly Logger logger;

    public PeopleDinner(Stats stats, Logger logger)
    {
        this.stats = stats;
        this.logger = logger;
    }

    public bool Accepts(Passengers passengers)
    {
        return passengers == Passengers.PEOPLE;
    }

    public void ServeDinner(Car car)
    {
        stats.RecordDinner(car);

        logger.Log(LogLevel.INFO,
            "Serving dinner to people in car " + car.Id);
    }
}