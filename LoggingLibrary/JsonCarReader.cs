using System;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;

public class JsonCarReader : CarReader
{
    private readonly Logger logger;

    public int RejectedCount { get; private set; }

    public JsonCarReader(Logger logger)
    {
        this.logger = logger;
    }

    //reads valid cars from a JSON file
    public List<Car> ReadAll(string path)
    {
        List<Car> cars = new List<Car>();
        RejectedCount = 0;

        using JsonDocument document =
            JsonDocument.Parse(File.ReadAllText(path));

        foreach (JsonElement element in document.RootElement.EnumerateArray())
        {
            try
            {
                Car car = Parse(element);
                cars.Add(car);

                logger.Log(LogLevel.TRACE,
                    "Car " + car.Id + " was read");
            }
            catch (InvalidCarException ex)
            {
                RejectedCount++;
                logger.Log(LogLevel.ERROR, ex.Message);
            }
        }

        return cars;
    }

    //validates one JSON car
    private Car Parse(JsonElement element)
    {
        if (element.ValueKind != JsonValueKind.Object)
        {
            throw new InvalidCarException("Expected a car object");
        }

        if (!element.TryGetProperty("id", out JsonElement idValue)
            || idValue.ValueKind != JsonValueKind.Number
            || !idValue.TryGetInt32(out int id))
        {
            throw new InvalidCarException("Invalid car ID");
        }

        string? typeValue = ReadString(element, "type");

        if (typeValue != "ELECTRIC" && typeValue != "GAS")
        {
            throw new InvalidCarException(
                "Car " + id + ": invalid type " + typeValue);
        }

        string? passengersValue = ReadString(element, "passengers");

        if (passengersValue != "PEOPLE" && passengersValue != "ROBOTS")
        {
            throw new InvalidCarException(
                "Car " + id + ": invalid passengers");
        }

        if (!element.TryGetProperty("isDining", out JsonElement diningValue)
            || (diningValue.ValueKind != JsonValueKind.True
            && diningValue.ValueKind != JsonValueKind.False))
        {
            throw new InvalidCarException(
                "Car " + id + ": invalid dining value");
        }

        if (!element.TryGetProperty("consumption", out JsonElement consumptionValue)
            || consumptionValue.ValueKind != JsonValueKind.Number
            || !consumptionValue.TryGetInt32(out int consumption)
            || consumption < 0)
        {
            throw new InvalidCarException(
                "Car " + id + ": invalid consumption");
        }

        return new Car(
            id,
            Enum.Parse<CarType>(typeValue),
            Enum.Parse<Passengers>(passengersValue),
            diningValue.GetBoolean(),
            consumption
        );
    }

    //safely reads a string property
    private string? ReadString(JsonElement element, string key)
    {
        if (element.TryGetProperty(key, out JsonElement value)
            && value.ValueKind == JsonValueKind.String)
        {
            return value.GetString();
        }

        return null;
    }
}