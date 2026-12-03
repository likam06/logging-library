using System.Collections.Generic;
using System.Text.Json;

public class Stats
{
    public int Electric { get; private set; }
    public int Gas { get; private set; }

    public int People { get; private set; }
    public int Robots { get; private set; }

    public int PeopleDining { get; private set; }
    public int RobotsDining { get; private set; }

    public long ElectricConsumption { get; private set; }
    public long GasConsumption { get; private set; }

    public int Rejected { get; private set; }
    public int Unserved { get; private set; }

    public int Served => Electric + Gas;
    public int Dining => PeopleDining + RobotsDining;
    public int NotDining => Served - Dining;
    public int Total => Served + Rejected + Unserved;

    //records a refueled car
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

        if (car.Passengers == Passengers.PEOPLE)
        {
            People++;
        }
        else
        {
            Robots++;
        }
    }

    //records a dining service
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

    public void SetRejectedCount(int count)
    {
        Rejected = count;
    }

    public void RecordUnserved()
    {
        Unserved++;
    }

    //returns the final statistics in JSON format
    public string ToJson(int? seed = null)
    {
        var result = new Dictionary<string, object>();

        if (seed.HasValue)
        {
            result["SEED"] = seed.Value;
        }

        result["TOTAL"] = Total;
        result["REJECTED"] = Rejected;
        result["SERVED"] = Served;
        result["UNSERVED"] = Unserved;
        result["ELECTRIC"] = Electric;
        result["GAS"] = Gas;
        result["PEOPLE"] = People;
        result["ROBOTS"] = Robots;
        result["DINING"] = Dining;
        result["NOT_DINING"] = NotDining;

        result["DINING_BY"] = new
        {
            PEOPLE = PeopleDining,
            ROBOTS = RobotsDining
        };

        result["CONSUMPTION"] = new
        {
            ELECTRIC = ElectricConsumption,
            GAS = GasConsumption
        };

        return JsonSerializer.Serialize(result,
            new JsonSerializerOptions
            {
                WriteIndented = true
            });
    }
}