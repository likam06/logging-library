using System.IO;

public class CarReaderFactory
{
    //selects the reader based on the file extension
    public static CarReader Create(string path, Logger logger)
    {
        return Path.GetExtension(path).ToLower() switch
        {
            ".txt" => new LinesCarReader(logger),
            ".json" => new JsonCarReader(logger),
            _ => throw new ConfigException(
                "Unsupported input format: " + path)
        };
    }
}