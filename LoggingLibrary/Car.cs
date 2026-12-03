public class Car
{
    public int Id { get; }
    public CarType Type { get; }
    public Passengers Passengers { get; }
    public bool IsDining { get; }
    public int Consumption { get; }

    public Car(int id, CarType type, Passengers passengers,
               bool isDining, int consumption)
    {
        Id = id;
        Type = type;
        Passengers = passengers;
        IsDining = isDining;
        Consumption = consumption;
    }
}