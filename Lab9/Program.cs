using HtmlAgilityPack;
using MathLibrary;
using System;

class Program
{
    public static void PrintLength(string? input)
    {
        if (input != null)
        {
            Console.WriteLine($"длина строки: {input.Length}");
        }
        else
        {
            Console.WriteLine("строки нет");
        }
    }

    public delegate void Logger(string message);
    public static void LogToConsole(string message)
    {
        Console.WriteLine(message);
    }
    static void Main()
    {
        // задание 1
        MathTools math = new MathTools();
        Console.WriteLine($"Add: {math.Add(2, 3)}");
        Console.WriteLine($"Multiply: {math.Multiply(2, 2)}");

        // задание 2
        var url = "https://example.com";
        var web = new HtmlWeb();
        var document = web.Load(url);

        var titleNode = document.DocumentNode.SelectSingleNode("//title");
        if (titleNode != null)
        {
            Console.WriteLine($"Title: {titleNode.InnerText}");
        }
        else
        {
            Console.WriteLine("Title not found");
        }

        // задание 3
        Logger logger = LogToConsole;
        logger("делегат");

        // задание 4
        Thermometer thermometer = new Thermometer();
        thermometer.TemperatureTooHigh += () => Console.WriteLine("температура слишком высокая");
        thermometer.Meas(123);

        // задание 5
        PrintLength("heellooo");
        PrintLength(null);

        // задание 6
        SmartLight light = new SmartLight { IsOn = false, Brightness = 60 };
        light.OnStateC += () =>
        {
            Console.WriteLine(light.IsOn ? "свет включён" : "свет выключен");
        };
        light.Toggle();

        string json = light.Serialize();
        Console.WriteLine($"JSON: {json}");

        SmartLight loadedLight = SmartLight.Deserialize(json);
        Console.WriteLine($"загруженный свет: {loadedLight.IsOn}");
    }
}