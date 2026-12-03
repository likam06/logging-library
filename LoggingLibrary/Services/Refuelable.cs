public interface Refuelable
{
    bool Accepts(CarType type);
    void Refuel(Car car);
}