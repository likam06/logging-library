using System;
using System.IO;
using System.Collections.Generic;

public class Config
{
    //stores configuration keys and values
    private readonly Dictionary<string, string> values = new();

    //reads configuration from a file
    public static Config Load(string path)
    {
        Config config = new Config();

        foreach (string rawLine in File.ReadAllLines(path))
        {
            string line = rawLine.Trim();

            if (line == "" || line.StartsWith("#"))
            {
                continue;
            }

            string[] parts = line.Split('=', 2);

            if (parts.Length != 2 || parts[0].Trim() == "")
            {
                throw new ConfigException("Invalid config line: " + line);
            }

            config.values[parts[0].Trim()] = parts[1].Trim();
        }

        return config;
    }

    //returns a value or null
    public string? Get(string key)
    {
        if (values.ContainsKey(key))
        {
            return values[key];
        }

        return null;
    }

    //returns a default value if the key is missing
    public string GetOr(string key, string defaultValue)
    {
        return Get(key) ?? defaultValue;
    }

    //allows access using config["key"]
    public string? this[string key]
    {
        get { return Get(key); }
    }

    //returns all station settings
    public IEnumerable<KeyValuePair<string, string>> GetStations()
    {
        foreach (var entry in values)
        {
            if (entry.Key.StartsWith("station."))
            {
                yield return entry;
            }
        }
    }
}