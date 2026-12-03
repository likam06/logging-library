public class Stats
{
    public int Electric { get; private set; }
    public int Gas { get; private set; }

    public int PeopleDining { get; private set; }
    public int RobotsDining { get; private set; }

    public long ElectricConsumption { get; private set; }
    public long GasConsumption { get; private set; }

    public void RecordFuel(Car car)
    {
        if (car.Type == CarType.ELECTRIC)
        {
            Electric++;
            ElectricConsumption += car.Consumption;
        }
        else
        {
            Gas++;
            GasConsumption += car.Consumption;
        }
    }

    public void RecordDinner(Car car)
    {
        if (car.Passengers == Passengers.PEOPLE)
        {
            PeopleDining++;
        }
        else
        {
            RobotsDining++;
        }
    }
}