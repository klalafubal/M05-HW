using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

public sealed class ConfigurationManager
{
    private static ConfigurationManager instance;

    private static readonly object syncRoot = new object();

    //словарь для настроек
    private Dictionary<string, string> settings;
    private string filePath = "config.txt";

    private ConfigurationManager()
    {
        Console.WriteLine("[System] Вызов приватного конструктора.");
        settings = new Dictionary<string, string>();
        LoadFromFile();
    }

    public static ConfigurationManager GetInstance()
    {
        if (instance == null)
        {
            lock (syncRoot) 
            {
                if (instance == null)
                {
                    instance = new ConfigurationManager();
                }
            }
        }
        return instance;
    }

    //методы для работы с настройками
    public void SetSetting(string key, string value)
    {
        lock (syncRoot)
        {
            settings[key] = value;
        }
    }

    public string GetSetting(string key)
    {
        lock (syncRoot)
        {
            return settings.ContainsKey(key) ? settings[key] : "Значение не найдено";
        }
    }

    //сохранение и загрузка из файла
    public void SaveToFile()
    {
        lock (syncRoot)
        {
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                foreach (var pair in settings)
                {
                    writer.WriteLine($"{pair.Key}:{pair.Value}");
                }
            }
            Console.WriteLine("Настройки успешно сохранены в файл.");
        }
    }

    public void LoadFromFile()
    {
        if (!File.Exists(filePath)) return;

        var lines = File.ReadAllLines(filePath);
        foreach (var line in lines)
        {
            var parts = line.Split(':');
            if (parts.Length == 2)
            {
                settings[parts[0]] = parts[1];
            }
        }
        Console.WriteLine("Настройки успешно загружены из файла.");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Тестирование Singleton в многопоточном режиме ===\n");

        // Запускаем 10 потоков одновременно
        Parallel.For(0, 10, i =>
        {
            ConfigurationManager manager = ConfigurationManager.GetInstance();
            Console.WriteLine($"Поток {Thread.CurrentThread.ManagedThreadId} получил экземпляр: {manager.GetHashCode()}");
        });

        // Работа с данными
        ConfigurationManager config = ConfigurationManager.GetInstance();
        config.SetSetting("Version", "1.0.4");
        config.SetSetting("Environment", "Production");
        config.SaveToFile();

        Console.WriteLine($"\nПроверка версии: {config.GetSetting("Version")}");

        Console.WriteLine("\nНажмите любую клавишу для завершения...");
        Console.ReadKey();
    }
}