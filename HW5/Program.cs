using System;
using System.Collections.Generic;
using System.IO;

public class ConfigurationManager
{
    private static ConfigurationManager _instance;
    private static readonly object _lock = new object();
    private Dictionary<string, string> _settings;
    private string _filePath = "config.txt";

    private ConfigurationManager()
    {
        _settings = new Dictionary<string, string>();
    }

    public static ConfigurationManager GetInstance()
    {
        if (_instance == null)
        {
            lock (_lock)
            {
                if (_instance == null)
                {
                    _instance = new ConfigurationManager();
                }
            }
        }
        return _instance;
    }

    public void LoadSettings()
    {
        try
        {
            if (File.Exists(_filePath))
            {
                string[] lines = File.ReadAllLines(_filePath);
                foreach (string line in lines)
                {
                    string[] parts = line.Split('=');
                    if (parts.Length == 2)
                    {
                        _settings[parts[0]] = parts[1];
                    }
                }
            }
        }
        catch (Exception)
        {
        }
    }

    public string ReadSetting(string key)
    {
        try
        {
            if (_settings.ContainsKey(key))
            {
                return _settings[key];
            }
            return null;
        }
        catch (Exception)
        {
            return null;
        }
    }

    public void UpdateSetting(string key, string value)
    {
        try
        {
            _settings[key] = value;
        }
        catch (Exception)
        {
        }
    }

    public void SaveSettings()
    {
        try
        {
            List<string> lines = new List<string>();
            foreach (var setting in _settings)
            {
                lines.Add($"{setting.Key}={setting.Value}");
            }
            File.WriteAllLines(_filePath, lines);
        }
        catch (Exception)
        {
        }
    }

    public void LoadFromDatabase()
    {
        try
        {
            _settings["db_connection"] = "localhost:5432";
            _settings["db_user"] = "admin";
        }
        catch (Exception)
        {
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        ConfigurationManager config1 = ConfigurationManager.GetInstance();
        ConfigurationManager config2 = ConfigurationManager.GetInstance();

        config1.UpdateSetting("theme", "dark");
        config1.UpdateSetting("language", "ru");

        config1.SaveSettings();

        config2.LoadSettings();
        string theme = config2.ReadSetting("theme");
        string language = config2.ReadSetting("language");

        config2.LoadFromDatabase();
        string dbConnection = config2.ReadSetting("db_connection");

        if (config1 == config2)
        {
            Console.WriteLine("Singleton works");
        }

        Console.ReadLine();
    }
}