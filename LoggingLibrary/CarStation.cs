public class CarStation
{
    public string Name { get; }

    private readonly Queue<Car> queue;
    private readonly Refuelable fuel;
    private readonly Dineable dining;
    private readonly Logger logger;

    public CarStation(string name, Queue<Car> queue,
                      Refuelable fuel, Dineable dining,
                      Logger logger)
    {
        Name = name;
        this.queue = queue;
        this.fuel = fuel;
        this.dining = dining;
        this.logger = logger;
    }

    //checks if the station can serve the car
    public bool CanServe(Car car)
    {
        if (!fuel.Accepts(car.Type))
        {
            return false;
        }

        if (car.IsDining && !dining.Accepts(car.Passengers))
        {
            return false;
        }

        return true;
    }

    //checks if the queue is full
    public bool IsFull()
    {
        return queue.IsFull();
    }

    //adds a car to the station queue
    public void AddCar(Car car)
    {
        queue.Enqueue(car);

        logger.Log(LogLevel.TRACE,
            "Car " + car.Id + " added to station " + Name);
    }

    //serves all waiting cars
    public void ServeCars()
    {
        int served = 0;

        while (!queue.IsEmpty())
        {
            Car car = queue.Dequeue();

            if (car.IsDining)
            {
                dining.ServeDinner(car);
            }

            fuel.Refuel(car);
            served++;
        }

        logger.Log(LogLevel.INFO,
            "Station " + Name + " served " + served + " cars");
    }
}