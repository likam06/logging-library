public class NoDining : Dineable
{
    public bool Accepts(Passengers passengers)
    {
        return false;
    }

    public void ServeDinner(Car car)
    {
        //no restaurant service
    }
}