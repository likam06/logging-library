
using System;
using System.Collections.Generic;
using System.Globalization;

//runs the car station application
if (args.Length == 1 && !args[0].StartsWith("--"))
{
    try
    {
        Config appConfig = Config.Load(args[0]);

        LoggerFactory appLoggerFactory = new LoggerFactory(appConfig);
        Logger appLogger = appLoggerFactory.Create("Main");

        Stats appStats = new Stats();

        //creates stations from configuration
        StationFactory appStationFactory = new StationFactory(
            appStats, appLoggerFactory);

        List<CarStation> appStations =
            appStationFactory.CreateAll(appConfig);

        //reads input file settings
        string appInputPath = appConfig.Get("input")
            ?? throw new ConfigException("Missing input path");

        if (!int.TryParse(appConfig.GetOr("serve.every", "5"),
            out int appServeEvery) || appServeEvery <= 0)
        {
            throw new ConfigException("Invalid serve.every value");
        }

        //creates the correct car reader
        CarReader appCarReader = CarReaderFactory.Create(
            appInputPath, appLoggerFactory.Create("CarReader"));

        List<Car> appCars = appCarReader.ReadAll(appInputPath);

        appStats.SetRejectedCount(appCarReader.RejectedCount);

        //creates the dispatcher
        Dispatcher appDispatcher = new Dispatcher(
            appStations,
            appServeEvery,
            appLoggerFactory.Create("Dispatcher"));

        //dispatches every valid car
        foreach (Car appCar in appCars)
        {
            try
            {
                appDispatcher.Dispatch(appCar);
            }
            catch (NoStationException ex)
            {
                appStats.RecordUnserved();
                appLogger.Log(LogLevel.ERROR, ex.Message);
            }
        }

        //serves all remaining cars
        appDispatcher.Finish();

        //prints and logs final statistics
        string appResult = appStats.ToJson();

        appLogger.Log(LogLevel.INFO, "Final statistics: " +
            appResult.Replace("\r", "").Replace("\n", ""));

        Console.WriteLine("\nFinal statistics:");
        Console.WriteLine(appResult);
    }
    catch (ConfigException ex)
    {
        Console.Error.WriteLine("ERROR: " + ex.Message);
        Environment.ExitCode = 1;
    }
    catch (System.IO.IOException ex)
    {
        Console.Error.WriteLine("ERROR: " + ex.Message);
        Environment.ExitCode = 1;
    }
    catch (System.Text.Json.JsonException ex)
    {
        Console.Error.WriteLine("ERROR: " + ex.Message);
        Environment.ExitCode = 1;
    }

    return;
}
//tests stations created from configuration
if (args.Length == 1 && args[0] == "--station-test")
{
    Config stationConfig = Config.Load("stations.conf");
    LoggerFactory stationLoggerFactory = new LoggerFactory(stationConfig);

    Stats stationStats = new Stats();

    StationFactory stationFactory = new StationFactory(
        stationStats, stationLoggerFactory);

    List<CarStation> stations = stationFactory.CreateAll(stationConfig);

    Console.WriteLine("Created stations: " + stations.Count);

    Car testCar = new Car(
        1, CarType.ELECTRIC, Passengers.PEOPLE, true, 25);

    foreach (CarStation station in stations)
    {
        Console.WriteLine(station.Name + " accepts car: "
            + station.CanServe(testCar));
    }

    foreach (CarStation station in stations)
    {
        if (station.CanServe(testCar) && !station.IsFull())
        {
            station.AddCar(testCar);
            station.ServeCars();
            break;
        }
    }

    Console.WriteLine("Electric cars: " + stationStats.Electric);
    Console.WriteLine("People dining: " + stationStats.PeopleDining);
    Console.WriteLine("Consumption: " + stationStats.ElectricConsumption);

    return;
}
//tests fueling and dining services
if (args.Length == 1 && args[0] == "--service-test")
{
    Stats serviceStats = new Stats();

    Logger serviceLogger = new Logger(
        "Services", new PatternFormatter(), new ConsoleSink());

    Refuelable electric = new ElectricStation(serviceStats, serviceLogger);
    Refuelable gas = new GasStation(serviceStats, serviceLogger);

    Dineable people = new PeopleDinner(serviceStats, serviceLogger);
    Dineable robots = new RobotDinner(serviceStats, serviceLogger);
    Dineable noDining = new NoDining();

    Car car1 = new Car(1, CarType.ELECTRIC, Passengers.PEOPLE, true, 25);
    Car car2 = new Car(2, CarType.GAS, Passengers.ROBOTS, true, 39);
    Car car3 = new Car(3, CarType.ELECTRIC, Passengers.PEOPLE, false, 16);

    electric.Refuel(car1);
    people.ServeDinner(car1);

    gas.Refuel(car2);
    robots.ServeDinner(car2);

    electric.Refuel(car3);
    noDining.ServeDinner(car3);

    Console.WriteLine("\nTesting compatibility:");
    Console.WriteLine("Electric accepts GAS: " + electric.Accepts(CarType.GAS));
    Console.WriteLine("People accepts ROBOTS: " + people.Accepts(Passengers.ROBOTS));
    Console.WriteLine("NoDining accepts PEOPLE: " + noDining.Accepts(Passengers.PEOPLE));

    Console.WriteLine("\nStatistics:");
    Console.WriteLine("Electric cars: " + serviceStats.Electric);
    Console.WriteLine("Gas cars: " + serviceStats.Gas);
    Console.WriteLine("People dining: " + serviceStats.PeopleDining);
    Console.WriteLine("Robots dining: " + serviceStats.RobotsDining);
    Console.WriteLine("Electric consumption: " + serviceStats.ElectricConsumption);
    Console.WriteLine("Gas consumption: " + serviceStats.GasConsumption);

    return;
}
//tests all three queue implementations
if (args.Length == 1 && args[0] == "--queue-test")
{
    Queue<int>[] queues =
    {
        new CircularQueue<int>(5),
        new LinkedQueue<int>(),
        new ArrayQueue<int>()
    };

    foreach (Queue<int> queue in queues)
    {
        Console.WriteLine("\nTesting " + queue.GetType().Name);

        for (int i = 1; i <= 4; i++)
        {
            queue.Enqueue(i);
        }

        Console.WriteLine("Size: " + queue.Size());
        Console.WriteLine("Removed: " + queue.Dequeue());
        Console.WriteLine("Removed: " + queue.Dequeue());

        queue.Enqueue(5);
        queue.Enqueue(6);
        queue.Enqueue(7);

        Console.WriteLine("Is full: " + queue.IsFull());

        try
        {
            if (queue.IsFull())
            {
                queue.Enqueue(8);
            }
        }
        catch (QueueFullException ex)
        {
            Console.WriteLine("Exception: " + ex.Message);
        }

        while (!queue.IsEmpty())
        {
            Console.WriteLine("Removed: " + queue.Dequeue());
        }

        Console.WriteLine("Is empty: " + queue.IsEmpty());

        try
        {
            queue.Dequeue();
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine("Exception: " + ex.Message);
        }
    }

    return;
}
//tests reading cars from a configured file
if (args.Length == 2 && args[0] == "--reader-test")
{
    try
    {
        Config readerConfig = Config.Load(args[1]);
        LoggerFactory readerFactory = new LoggerFactory(readerConfig);

        string inputPath = readerConfig.Get("input")
            ?? throw new ConfigException("Missing input path");

        CarReader carReader = CarReaderFactory.Create(
            inputPath, readerFactory.Create("CarReader"));

        List<Car> validCars = carReader.ReadAll(inputPath);

        Console.WriteLine("Total: " +
            (validCars.Count + carReader.RejectedCount));

        Console.WriteLine("Valid: " + validCars.Count);
        Console.WriteLine("Rejected: " + carReader.RejectedCount);
    }
    catch (ConfigException ex)
    {
        Console.Error.WriteLine("ERROR: " + ex.Message);
        Environment.ExitCode = 1;
    }
    catch (System.IO.IOException ex)
    {
        Console.Error.WriteLine("ERROR: " + ex.Message);
        Environment.ExitCode = 1;
    }
    catch (System.Text.Json.JsonException ex)
    {
        Console.Error.WriteLine("ERROR: " + ex.Message);
        Environment.ExitCode = 1;
    }

    return;
}
//tests the logger configuration
if (args.Length == 2 && args[0] == "--config-test")
{
    try
    {
        Config configTest = Config.Load(args[1]);
        LoggerFactory factoryTest = new LoggerFactory(configTest);

        Logger configLogger = factoryTest.Create("ConfigTest");

        configLogger.Log(LogLevel.TRACE, "Testing TRACE level");
        configLogger.Log(LogLevel.INFO, "Testing INFO level");
        configLogger.Log(LogLevel.WARN, "Testing WARN level");
        configLogger.Log(LogLevel.ERROR, "Testing ERROR level");
    }
    catch (ConfigException ex)
    {
        Console.Error.WriteLine("ERROR: " + ex.Message);
        Environment.ExitCode = 1;
    }
    catch (System.IO.IOException ex)
    {
        Console.Error.WriteLine("ERROR: " + ex.Message);
        Environment.ExitCode = 1;
    }

    return;
}
//tests console and file logging
Sink testMultiSink = new MultiSink(new List<Sink>
{
    new ConsoleSink(),
    new FileSink("a1-test.log")
});

//tests JSON logging
Logger jsonLogger = new Logger(
    "JsonTest",
    new JsonFormatter(),
    new ConsoleSink()
);

jsonLogger.Log(LogLevel.INFO, "Testing JSON formatter");
jsonLogger.Log(LogLevel.ERROR, "Invalid input");

Logger multiLogger = new Logger("MultiTest", new PatternFormatter(), testMultiSink);

multiLogger.Log(LogLevel.INFO, "Testing MultiSink");

//creates a validator object
ParenthesesValidator validator = new ParenthesesValidator();

//sets the minimum logging level
Logger.SetLevel(LogLevel.TRACE);

//tests different parentheses combinations
string[] testCases =
{
    "()",
    ")((()))",
    "(",
    "(())((()())())"
};

foreach (string input in testCases)
{
    Console.WriteLine("\nTesting: " + input);

    bool result = validator.IsValid(input);

    Console.WriteLine("Result: " + result);
}

//tests random messages
PatternFormatter.SetFormat("[%t] [%l] [%n]: %r");

Console.WriteLine("\nTesting random messages:");
validator.IsValid("()");
//tests log level filtering
Console.WriteLine("\nTesting INFO level:");

Logger.SetLevel(LogLevel.INFO);
PatternFormatter.SetFormat("[%l] [%n]: %m");

validator.IsValid("()");
//tests custom log format
Console.WriteLine("\nTesting custom format:");

Logger.SetLevel(LogLevel.TRACE);
PatternFormatter.SetFormat("%l - %m");

validator.IsValid("()");

//tests WARN and ERROR visibility
Console.WriteLine("\nTesting WARN and ERROR:");

Logger.SetLevel(LogLevel.INFO);

Logger testLogger = new Logger("TestLogger", new PatternFormatter(), new ConsoleSink());

testLogger.Log(LogLevel.WARN, "Warning message");
testLogger.Log(LogLevel.ERROR, "Error message");
//tests the formatter separately
Console.WriteLine("\nTesting Formatter:");

Formatter formatter = new PatternFormatter();

string formattedMessage = formatter.Format(
    LogLevel.INFO,
    "TestLogger",
    "Hello from Formatter"
);

Console.WriteLine(formattedMessage);
//tests a custom formatter format
PatternFormatter.SetFormat("[%l] %n: %m");

Console.WriteLine(formatter.Format(
    LogLevel.WARN,
    "TestLogger",
    "Custom format test"
));
//tests aggregation with shared objects
Console.WriteLine("\nTesting Aggregation:");

Formatter sharedFormatter = new PatternFormatter();
ConsoleSink sharedSink = new ConsoleSink();

Logger firstLogger = new Logger("First", sharedFormatter, sharedSink);
Logger secondLogger = new Logger("Second", sharedFormatter, sharedSink);

firstLogger.Log(LogLevel.INFO, "First logger message");
secondLogger.Log(LogLevel.INFO, "Second logger message");
//tests display comparison
Console.WriteLine("\nTesting Display:");

Display dell = new Display("Dell-U2723QE", 3840, 2160, 163.0f);
Display lg = new Display("LG-27GP850", 2560, 1440, 108.8f);
Display samsung = new Display("Samsung-Odyssey-G5", 2560, 1440, 93.0f);

Console.WriteLine(dell.CompareWithMonitor(lg));
Console.WriteLine(lg.CompareWithMonitor(samsung));
Console.WriteLine(samsung.CompareWithMonitor(dell));
//tests display managers
Console.WriteLine("\nTesting DisplayManager:");

DisplayManager bob = new DisplayManager("Bob");
DisplayManager alice = new DisplayManager("Alice");

//assigns displays to managers
bob.AssignDisplay(dell);
bob.AssignDisplay(lg);
bob.AssignDisplay(samsung);

alice.AssignDisplay(dell);
alice.AssignDisplay(samsung);

//tests manager assistance
Console.WriteLine("\nBob compares displays:");
bob.Assist();

//tests buying a display
Console.WriteLine("\nBob buys Dell:");
bob.BuyDisplay(dell);

//tests the remaining displays
Console.WriteLine("\nBob after purchase:");
bob.Assist();

Console.WriteLine("\nAlice after Bob's purchase:");
alice.Assist();
//tests reading commands from a file
Console.WriteLine("\nTesting CommandReader:");

Logger readerLogger = new Logger("CommandReader", sharedFormatter, sharedSink);
CommandReader reader = new CommandReader(readerLogger);

string filePath = args.Length > 0 ? args[0] : "LoggingLibrary/shop-monday.txt";
string[] commands = reader.ReadCommands(filePath);
//stores managers and displays created from commands
List<DisplayManager> shopManagers = new List<DisplayManager>();
List<Display> shopDisplays = new List<Display>();


Logger.SetLevel(LogLevel.TRACE);
PatternFormatter.SetFormat("[%l] %n: %m");

Logger parserLogger = new Logger("Parser", sharedFormatter, sharedSink);

//finds a manager by name
DisplayManager? FindManager(string name)
{
    foreach (DisplayManager manager in shopManagers)
    {
        if (manager.Name == name)
        {
            return manager;
        }
    }

    return null;
}

//finds a display by model
Display? FindDisplay(string model)
{
    foreach (Display display in shopDisplays)
    {
        if (display.Model == model)
        {
            return display;
        }
    }

    return null;
}

//processes commands from the file
for (int i = 0; i < commands.Length; i++)
{
    string[] words = commands[i].Split(' ', StringSplitOptions.RemoveEmptyEntries);
    int line = i + 1;

    //skips empty lines and comments
    if (words.Length == 0 || words[0].StartsWith("#"))
    {
        continue;
    }

    //creates a manager
    if (words[0] == "MANAGER")
    {
        if (words.Length != 2)
        {
            parserLogger.Log(LogLevel.ERROR, "Line " + line + ": Invalid MANAGER command");
            continue;
        }

        if (FindManager(words[1]) != null)
        {
            parserLogger.Log(LogLevel.ERROR, "Line " + line + ": Manager already exists");
            continue;
        }

        DisplayManager manager = new DisplayManager(
            words[1],
            new Logger("Manager", sharedFormatter, sharedSink)
        );

        shopManagers.Add(manager);
    }

    //creates a display
    else if (words[0] == "DISPLAY")
    {
        if (words.Length != 5 ||
            !int.TryParse(words[2], out int width) ||
            !int.TryParse(words[3], out int height) ||
            !float.TryParse(words[4], NumberStyles.Float, CultureInfo.InvariantCulture, out float ppi) ||
            width <= 0 || height <= 0 || ppi <= 0)
        {
            parserLogger.Log(LogLevel.ERROR, "Line " + line + ": Invalid DISPLAY command");
            continue;
        }

        if (FindDisplay(words[1]) != null)
        {
            parserLogger.Log(LogLevel.ERROR, "Line " + line + ": Display already exists");
            continue;
        }

        Display display = new Display(
            words[1], width, height, ppi,
            new Logger("Display", sharedFormatter, sharedSink)
        );

        shopDisplays.Add(display);
    }

    //assigns a display to a manager
    else if (words[0] == "ASSIGN")
    {
        if (words.Length != 3)
        {
            parserLogger.Log(LogLevel.ERROR, "Line " + line + ": Invalid ASSIGN command");
            continue;
        }

        Display? display = FindDisplay(words[1]);
        DisplayManager? manager = FindManager(words[2]);

        if (display == null || manager == null)
        {
            parserLogger.Log(LogLevel.ERROR, "Line " + line + ": Display or manager not found");
            continue;
        }

        manager.AssignDisplay(display);
    }

    //compares two displays
    else if (words[0] == "COMPARE")
    {
        if (words.Length != 3)
        {
            parserLogger.Log(LogLevel.ERROR, "Line " + line + ": Invalid COMPARE command");
            continue;
        }

        Display? first = FindDisplay(words[1]);
        Display? second = FindDisplay(words[2]);

        if (first == null || second == null)
        {
            parserLogger.Log(LogLevel.ERROR, "Line " + line + ": Display not found");
            continue;
        }

        Console.WriteLine(first.CompareWithMonitor(second));
    }

    //helps a manager compare assigned displays
    else if (words[0] == "ASSIST")
    {
        if (words.Length != 2)
        {
            parserLogger.Log(LogLevel.ERROR, "Line " + line + ": Invalid ASSIST command");
            continue;
        }

        DisplayManager? manager = FindManager(words[1]);

        if (manager == null)
        {
            parserLogger.Log(LogLevel.ERROR, "Line " + line + ": Manager not found");
            continue;
        }

        Console.WriteLine("\n" + manager.Name + " compares displays:");
        manager.Assist();
    }

    //removes a purchased display from a manager
    else if (words[0] == "BUY")
    {
        if (words.Length != 3)
        {
            parserLogger.Log(LogLevel.ERROR, "Line " + line + ": Invalid BUY command");
            continue;
        }

        Display? display = FindDisplay(words[1]);
        DisplayManager? manager = FindManager(words[2]);

        if (display == null || manager == null)
        {
            parserLogger.Log(LogLevel.ERROR, "Line " + line + ": Display or manager not found");
            continue;
        }

        if (manager.BuyDisplay(display) == null)
        {
            parserLogger.Log(LogLevel.ERROR, "Line " + line + ": Purchase failed");
        }
    }

    //handles unknown commands
    else
    {
        parserLogger.Log(LogLevel.ERROR, "Line " + line + ": Unknown command " + words[0]);
    }
}
